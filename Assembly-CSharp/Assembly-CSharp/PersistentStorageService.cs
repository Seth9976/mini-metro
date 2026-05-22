using System;
using System.Collections.Generic;
using System.Diagnostics;
using Metro;

// Token: 0x020002C5 RID: 709
public class PersistentStorageService
{
	// Token: 0x1400001C RID: 28
	// (add) Token: 0x06001E69 RID: 7785 RVA: 0x000CBAE8 File Offset: 0x000C9CE8
	// (remove) Token: 0x06001E6A RID: 7786 RVA: 0x000CBB20 File Offset: 0x000C9D20
	public event Action<PersistentStorageServiceStatus> StatusChanged;

	// Token: 0x06001E6B RID: 7787 RVA: 0x000CBB58 File Offset: 0x000C9D58
	public PersistentStorageService()
	{
		this._provider.StatusChanged += this.OnStatusChanged;
	}

	// Token: 0x06001E6C RID: 7788 RVA: 0x000CBBD0 File Offset: 0x000C9DD0
	public void LoadAll(Action loadCompletedCallback)
	{
		if (loadCompletedCallback != null)
		{
			this._loadCallbacks.Add(loadCompletedCallback);
		}
		using (this._auditTrail.OpenEvent("IPersistentStorageProvider.LoadAll", null))
		{
			this._provider.LoadAll(new Action(this.OnLoadCompleted));
		}
	}

	// Token: 0x06001E6D RID: 7789 RVA: 0x000CBC34 File Offset: 0x000C9E34
	public bool Store(string filename, byte[] data, StoreCompleted storeCompletedCallback)
	{
		this._storableDataToWrite[filename] = data;
		this._filenamesToDelete.Remove(filename);
		this._auditTrail.RecordEvent("PersistentStorageService.Store", delegate(Dictionary<string, string> metadata)
		{
			metadata["filename"] = filename;
			metadata["stackTrace"] = new StackTrace(4).ToString();
		});
		if (storeCompletedCallback != null)
		{
			List<StoreCompleted> list;
			if (!this._storeCallbacks.TryGetValue(filename, out list))
			{
				list = new List<StoreCompleted>();
				this._storeCallbacks.Add(filename, list);
			}
			list.Add(storeCompletedCallback);
		}
		return true;
	}

	// Token: 0x06001E6E RID: 7790 RVA: 0x000CBCC8 File Offset: 0x000C9EC8
	public bool Delete(string filename)
	{
		if (string.IsNullOrEmpty(filename))
		{
			return false;
		}
		this._auditTrail.RecordEvent("PersistentStorageService.Delete", delegate(Dictionary<string, string> metadata)
		{
			metadata["filename"] = filename;
			metadata["stackTrace"] = new StackTrace(4).ToString();
		});
		this._filenamesToDelete.Add(filename);
		this._storableDataToWrite.Remove(filename);
		List<StoreCompleted> list;
		if (this._storeCallbacks.TryGetValue(filename, out list))
		{
			foreach (StoreCompleted storeCompleted in list)
			{
				storeCompleted(StoreOperationResult.Cancelled);
			}
			this._storeCallbacks.Remove(filename);
		}
		return true;
	}

	// Token: 0x17000791 RID: 1937
	// (get) Token: 0x06001E6F RID: 7791 RVA: 0x000CBD98 File Offset: 0x000C9F98
	public PersistentStorageServiceStatus Status
	{
		get
		{
			return this._status;
		}
	}

	// Token: 0x06001E70 RID: 7792 RVA: 0x000CBDA0 File Offset: 0x000C9FA0
	public void Update()
	{
		if (this._hasProviderCompletedInitialLoad)
		{
			if (this._filenamesToDelete.Count > 0)
			{
				using (HashSet<string>.Enumerator enumerator = this._filenamesToDelete.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string filenameToDelete = enumerator.Current;
						using (this._auditTrail.OpenEvent("IPersistentStorageProvider.Delete", delegate(Dictionary<string, string> metadata)
						{
							metadata["filename"] = filenameToDelete;
						}))
						{
							if (!this._provider.Delete(filenameToDelete))
							{
								Debug.LogWarning("Failed to delete {0}. This is being ignored for now but is not ideal.", new object[] { filenameToDelete });
							}
						}
					}
				}
				this._filenamesToDelete.Clear();
			}
			if (this._playersToDelete.Count > 0)
			{
				using (HashSet<string>.Enumerator enumerator = this._playersToDelete.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string playerToDelete = enumerator.Current;
						using (this._auditTrail.OpenEvent("IPersistentStorageProvider.DeletePlayer", delegate(Dictionary<string, string> metadata)
						{
							metadata["playerId"] = playerToDelete;
						}))
						{
							if (!this._provider.DeletePlayer(playerToDelete))
							{
								Debug.LogWarning("Failed to delete storables for player {0}. This is being ignored for now but is not ideal.", new object[] { playerToDelete });
							}
						}
					}
				}
				this._playersToDelete.Clear();
			}
			if (this._storableDataToWrite.Count > 0)
			{
				foreach (KeyValuePair<string, byte[]> keyValuePair in this._storableDataToWrite)
				{
					string filename = keyValuePair.Key;
					byte[] value = keyValuePair.Value;
					using (this._auditTrail.OpenEvent("IPersistentStorageProvider.Store", delegate(Dictionary<string, string> metadata)
					{
						metadata["filename"] = filename;
					}))
					{
						if (!this._provider.Store(filename, value, new NamedStoreCompleted(this.OnStoreCompleted)))
						{
							Debug.LogWarning("Failed to store {0}. Data loss may occur.", new object[] { filename });
						}
					}
				}
				this._storableDataToWrite.Clear();
			}
		}
		this._provider.Update();
	}

	// Token: 0x06001E71 RID: 7793 RVA: 0x000CC03C File Offset: 0x000CA23C
	private void OnLoadCompleted()
	{
		this._hasProviderCompletedInitialLoad = true;
		foreach (Action action in this._loadCallbacks)
		{
			action();
		}
		this._loadCallbacks.Clear();
	}

	// Token: 0x06001E72 RID: 7794 RVA: 0x000CC0A0 File Offset: 0x000CA2A0
	private void OnStoreCompleted(string filename, StoreOperationResult result)
	{
		this._auditTrail.RecordEvent("PersistentStorageService.OnStoreCompleted", delegate(Dictionary<string, string> metadata)
		{
			metadata["filename"] = filename;
			metadata["result"] = result.ToString();
		});
		List<StoreCompleted> list;
		if (this._storeCallbacks.TryGetValue(filename, out list))
		{
			foreach (StoreCompleted storeCompleted in list)
			{
				storeCompleted(result);
			}
			this._storeCallbacks.Remove(filename);
		}
	}

	// Token: 0x06001E73 RID: 7795 RVA: 0x000CC148 File Offset: 0x000CA348
	private void OnStatusChanged(PersistentStorageServiceStatus status)
	{
		this._auditTrail.RecordEvent("PersistentStorageService.OnStatusChanged", delegate(Dictionary<string, string> metadata)
		{
			if (this._status.issues != status.issues)
			{
				metadata["oldIssues"] = this._status.issues.ToString();
				metadata["newIssues"] = status.issues.ToString();
			}
			if (this._status.messageKey != status.messageKey)
			{
				metadata["oldMessage"] = this._status.messageKey;
				metadata["newMessage"] = status.messageKey;
			}
		});
		this._status = status;
		Action<PersistentStorageServiceStatus> statusChanged = this.StatusChanged;
		if (statusChanged == null)
		{
			return;
		}
		statusChanged(status);
	}

	// Token: 0x040014C3 RID: 5315
	private PersistentStorageServiceStatus _status;

	// Token: 0x040014C4 RID: 5316
	private bool _hasProviderCompletedInitialLoad;

	// Token: 0x040014C5 RID: 5317
	private readonly List<Action> _loadCallbacks = new List<Action>();

	// Token: 0x040014C6 RID: 5318
	private readonly Dictionary<string, byte[]> _storableDataToWrite = new Dictionary<string, byte[]>();

	// Token: 0x040014C7 RID: 5319
	private readonly Dictionary<string, List<StoreCompleted>> _storeCallbacks = new Dictionary<string, List<StoreCompleted>>();

	// Token: 0x040014C8 RID: 5320
	private readonly HashSet<string> _filenamesToDelete = new HashSet<string>();

	// Token: 0x040014C9 RID: 5321
	private readonly HashSet<string> _playersToDelete = new HashSet<string>();

	// Token: 0x040014CB RID: 5323
	private iCloudStorage _provider = new iCloudStorage();

	// Token: 0x040014CC RID: 5324
	private Debug.StorageAuditTrail _auditTrail = Debug.StorageAuditTrail.Instance;
}
