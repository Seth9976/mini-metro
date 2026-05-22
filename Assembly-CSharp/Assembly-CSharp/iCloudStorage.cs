using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using AOT;
using Metro;
using UnityEngine;

// Token: 0x020002B2 RID: 690
public class iCloudStorage
{
	// Token: 0x06001E12 RID: 7698 RVA: 0x000CA4BC File Offset: 0x000C86BC
	public void Update()
	{
		if (!this._hasInitialLoadCompleted)
		{
			if (this.CanNotifyInitialLoad)
			{
				global::Metro.Debug.Log("Processing data for initial load.");
				if (this.IsSignedIn)
				{
					global::Metro.Debug.Log("Device is signed in to iCloud.");
					this.LoadiCloudFiles();
					this.LoadCachedFiles(this.iCloudUserCachePath);
				}
				else
				{
					global::Metro.Debug.Log("Device is not signed in to iCloud.");
					this.LoadCachedFiles(iCloudStorage.UnsyncedCachePath);
				}
				this._hasInitialLoadCompleted = true;
				if (this._loadCallback != null)
				{
					this._loadCallback();
					this._loadCallback = null;
				}
			}
			return;
		}
		if (this._haveFilesChanged)
		{
			global::Metro.Debug.Log("Processing changes to iCloud data.");
			this._haveFilesChanged = false;
			using (this._auditTrail.OpenEvent("iCloudStorage.LoadChangedFiles", null))
			{
				iCloudStorage.iCloudForEachChangedFile(Marshal.GetFunctionPointerForDelegate<Action<string>>(new Action<string>(iCloudStorage.OnFileChangedDelegate)));
			}
		}
	}

	// Token: 0x06001E13 RID: 7699 RVA: 0x000CA5A0 File Offset: 0x000C87A0
	public void LoadAll(Action loadCompleteCallback)
	{
		if (!this._hasConnected)
		{
			this._kernel.Connect();
			this._hasConnected = true;
			this._kernel.UserChanged += this.OnUserChanged;
			this._kernel.FilesChanged += this.OnFilesChanged;
			this._kernel.LoadCompleted += this.OnLoadCompleted;
			this._kernel.FileDeleted += this.OnFileDeleted;
			this._kernel.UserMessageChanged += this.OnUserMessageChanged;
			this._kernel.FileStored += this.OnFileStored;
		}
		if (!this._hasInitialLoadCompleted)
		{
			this._loadCallback = loadCompleteCallback;
			this._isInitialLoadRequested = true;
			return;
		}
	}

	// Token: 0x06001E14 RID: 7700 RVA: 0x000CA66C File Offset: 0x000C886C
	public bool Store(string filename, byte[] data, NamedStoreCompleted storeCompleteCallback)
	{
		if (storeCompleteCallback != null)
		{
			List<NamedStoreCompleted> list;
			if (!this._storeCallbacks.TryGetValue(filename, out list))
			{
				list = new List<NamedStoreCompleted>();
				this._storeCallbacks.Add(filename, list);
			}
			list.Add(storeCompleteCallback);
		}
		GCHandle gchandle = GCHandle.Alloc(data, GCHandleType.Pinned);
		bool didiCloudWriteSucceed = iCloudStorage.iCloudWriteFile(filename, gchandle.AddrOfPinnedObject(), data.Length);
		if (!didiCloudWriteSucceed)
		{
			global::Metro.Debug.LogWarning("Failed to write {0} to iCloud.", new object[] { filename });
			if (storeCompleteCallback != null)
			{
				storeCompleteCallback(filename, StoreOperationResult.Failed);
			}
		}
		gchandle.Free();
		this._auditTrail.RecordEvent("iCloudWriteFile", delegate(Dictionary<string, string> metadata)
		{
			metadata["filename"] = filename;
			metadata["didSucceed"] = didiCloudWriteSucceed.ToString();
		});
		string cachedFilepath = Path.Combine(this.ActiveCachePath, filename);
		bool flag = true;
		int num;
		if (!this._localCache.HasSpaceToWriteFile(cachedFilepath, data.Length, out num))
		{
			global::Metro.Debug.LogWarning("Unable to write {0} ({1} bytes) to the cache. We need to delete {2} bytes.", new object[] { filename, data.Length, num });
			IStorableTypeHandler handlerForType = this._storableTypeHandlerRegistry.GetHandlerForType<GameArchive>();
			if (num > 0)
			{
				global::Metro.Debug.Log("Deleting the local cache for other iCloud accounts.");
				foreach (string text in this._localCache.GetDirectoriesInDirectory(iCloudStorage.iCloudCachePath))
				{
					if (num <= 0)
					{
						break;
					}
					if (text != this._userId)
					{
						global::Metro.Debug.Log("Deleting the local cache for iCloud account {0}.", new object[] { text });
						string text2 = Path.Combine(iCloudStorage.iCloudCachePath, text);
						foreach (string text3 in this._localCache.GetFilenamesInDirectory(text2))
						{
							string text4 = Path.Combine(text2, text3);
							int fileSize = this._localCache.GetFileSize(text4);
							if (this._localCache.DeleteFile(text4))
							{
								global::Metro.Debug.Log("Deleted {0}, freeing up {1} bytes.", new object[] { text4, fileSize });
								num -= fileSize;
							}
							else
							{
								global::Metro.Debug.LogWarning("Failed to delete {0}.", new object[] { text4 });
							}
						}
					}
				}
			}
			if (num > 0 && this.IsSignedIn && handlerForType != null)
			{
				global::Metro.Debug.Log("Deleting the local cache of saved games.");
				foreach (string text5 in this._localCache.GetFilenamesInDirectory(this.ActiveCachePath))
				{
					string text6;
					string text7;
					if (text5 != filename && handlerForType.IsFilenameRecognized(text5, out text6, out text7))
					{
						string text8 = Path.Combine(this.ActiveCachePath, text5);
						int fileSize2 = this._localCache.GetFileSize(text8);
						if (this._localCache.DeleteFile(text8))
						{
							global::Metro.Debug.Log("Deleted {0}, freeing up {1} bytes.", new object[] { text8, fileSize2 });
							num -= fileSize2;
						}
						else
						{
							global::Metro.Debug.LogWarning("Failed to delete {0}.", new object[] { text8 });
						}
					}
				}
			}
			flag = num <= 0;
			if (!flag)
			{
				global::Metro.Debug.LogWarning("Unable to write {0}! We needed to free {1} additional bytes to make space for it.", new object[] { filename, num });
			}
		}
		bool didCacheWriteSucceed = false;
		if (flag)
		{
			didCacheWriteSucceed = this._localCache.WriteFile(cachedFilepath, data);
			if (!didCacheWriteSucceed)
			{
				global::Metro.Debug.LogWarning("Failed to write {0} to the iCloud cache.", new object[] { filename });
			}
		}
		this._auditTrail.RecordEvent("iCloudCache.WriteFile", delegate(Dictionary<string, string> metadata)
		{
			metadata["filepath"] = cachedFilepath;
			metadata["didSucceed"] = didCacheWriteSucceed.ToString();
		});
		return didiCloudWriteSucceed & didCacheWriteSucceed;
	}

	// Token: 0x06001E15 RID: 7701 RVA: 0x000CAA78 File Offset: 0x000C8C78
	public bool Delete(string filename)
	{
		bool didiCloudDeleteSucceed = iCloudStorage.iCloudDeleteFile(filename);
		if (!didiCloudDeleteSucceed)
		{
			global::Metro.Debug.LogWarning("Failed to delete {0} from iCloud.", new object[] { filename });
		}
		this._auditTrail.RecordEvent("iCloudDeleteFile", delegate(Dictionary<string, string> metadata)
		{
			metadata["filename"] = filename;
			metadata["didSucceed"] = didiCloudDeleteSucceed.ToString();
		});
		string cachedFilepath = Path.Combine(this.ActiveCachePath, filename);
		bool didCacheDeleteSucceed = this._localCache.DeleteFile(cachedFilepath);
		if (!didCacheDeleteSucceed)
		{
			global::Metro.Debug.LogWarning("Failed to delete {0} from the iCloud cache.", new object[] { filename });
		}
		this._auditTrail.RecordEvent("iCloudCache.DeleteFile", delegate(Dictionary<string, string> metadata)
		{
			metadata["filepath"] = cachedFilepath;
			metadata["didSucceed"] = didCacheDeleteSucceed.ToString();
		});
		return didiCloudDeleteSucceed & didCacheDeleteSucceed;
	}

	// Token: 0x06001E16 RID: 7702 RVA: 0x000CAB58 File Offset: 0x000C8D58
	public bool DeletePlayer(string playerIdToDelete)
	{
		this._playerIdToDelete = playerIdToDelete;
		this._filenamesToDelete.Clear();
		iCloudStorage.iCloudForEachFile(Marshal.GetFunctionPointerForDelegate<Action<string>>(new Action<string>(iCloudStorage.OnFileQueriedForDeletionDelegate)));
		using (List<string>.Enumerator enumerator = this._filenamesToDelete.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				string filenameToDelete = enumerator.Current;
				iCloudStorage.iCloudDeleteFile(filenameToDelete);
				this._auditTrail.RecordEvent("iCloudDeleteFile", delegate(Dictionary<string, string> metadata)
				{
					metadata["filename"] = filenameToDelete;
				});
			}
		}
		this._filenamesToDelete.Clear();
		foreach (string text in this._localCache.GetFilenamesInDirectory(this.ActiveCachePath))
		{
			string text2;
			string text3;
			if (this._storableTypeHandlerRegistry.IsFilenameRecognized(text, out text2, out text3) && text2 == playerIdToDelete)
			{
				string cachedFilepath = Path.Combine(this.ActiveCachePath, text);
				this._localCache.DeleteFile(cachedFilepath);
				this._auditTrail.RecordEvent("iCloudCache.DeleteFile", delegate(Dictionary<string, string> metadata)
				{
					metadata["filepath"] = cachedFilepath;
				});
			}
		}
		return true;
	}

	// Token: 0x1400001B RID: 27
	// (add) Token: 0x06001E17 RID: 7703 RVA: 0x000CACB4 File Offset: 0x000C8EB4
	// (remove) Token: 0x06001E18 RID: 7704 RVA: 0x000CACEC File Offset: 0x000C8EEC
	public event Action<PersistentStorageServiceStatus> StatusChanged;

	// Token: 0x06001E19 RID: 7705 RVA: 0x000CAD24 File Offset: 0x000C8F24
	public iCloudStorage()
	{
		global::Metro.Debug.Assert(iCloudStorage.Instance == null);
		iCloudStorage.Instance = this;
		this._reachability.ConnectivityChanged += this.OnInternetConnectivityChanged;
	}

	// Token: 0x1700078B RID: 1931
	// (get) Token: 0x06001E1A RID: 7706 RVA: 0x000CADB0 File Offset: 0x000C8FB0
	private bool CanNotifyInitialLoad
	{
		get
		{
			if (!this._isInitialLoadRequested)
			{
				return false;
			}
			if (Application.isEditor)
			{
				global::Metro.Debug.Log("Can notify because this is being run in the editor.");
				return true;
			}
			float timeSinceConnection = this._kernel.TimeSinceConnection;
			if (timeSinceConnection > iCloudStorage.ConnectionTimeout)
			{
				global::Metro.Debug.Log("Can notify because the connection has timed out after {0}s.", new object[] { timeSinceConnection });
				return true;
			}
			if (!this._hasUserChanged)
			{
				return false;
			}
			if (!this.IsSignedIn)
			{
				global::Metro.Debug.Log("Can notify because no user is signed in.");
				return true;
			}
			if (this._reachability.Connectivity == InternetConnectivity.Disconnected)
			{
				this.SetStatusIssues(PersistentStorageServiceIssues.NotAvailable);
				global::Metro.Debug.Log("Can notify because we have no internet connection.");
				return true;
			}
			if (this._hasLoadCompleted)
			{
				global::Metro.Debug.Log("Can notify because the load has completed in {0}s.", new object[] { timeSinceConnection });
				return true;
			}
			return false;
		}
	}

	// Token: 0x06001E1B RID: 7707 RVA: 0x000CAE6C File Offset: 0x000C906C
	private void LoadCachedFiles(string localDirectory)
	{
		using (this._auditTrail.OpenEvent("iCloudStorage.LoadCachedFiles", delegate(Dictionary<string, string> metadata)
		{
			metadata["directory"] = localDirectory;
		}))
		{
			foreach (string text in this._localCache.GetFilenamesInDirectory(localDirectory))
			{
				this.LoadStorableFromCache(localDirectory, text);
			}
		}
	}

	// Token: 0x06001E1C RID: 7708 RVA: 0x000CAF0C File Offset: 0x000C910C
	private IStorable LoadStorableFromCache(string cacheDirectory, string cacheFilename)
	{
		string filepath = cacheFilename;
		if (!string.IsNullOrEmpty(cacheDirectory))
		{
			filepath = Path.Combine(cacheDirectory, filepath);
		}
		IStorable storable;
		using (this._auditTrail.OpenEvent("iCloudStorage.LoadStorableFromCache", delegate(Dictionary<string, string> metadata)
		{
			metadata["filepath"] = filepath;
		}))
		{
			string text;
			string text2;
			IStorableTypeHandler handlerForFilename = this._storableTypeHandlerRegistry.GetHandlerForFilename(cacheFilename, out text, out text2);
			if (handlerForFilename == null)
			{
				global::Metro.Debug.LogWarning("Could not file storable type handler for {0}.", new object[] { cacheFilename });
				storable = null;
			}
			else
			{
				byte[] array = this._localCache.ReadFile(filepath);
				if (array == null)
				{
					global::Metro.Debug.LogWarning("Could not load data from cached file at path {0}.", new object[] { filepath });
					storable = null;
				}
				else
				{
					IStorable storable2 = handlerForFilename.Load(array);
					if (storable2 == null)
					{
						global::Metro.Debug.LogWarning("Failed to load cached storable from path {0}.", new object[] { filepath });
						storable = null;
					}
					else
					{
						storable2.IsAuthoritative = false;
						handlerForFilename.ProcessLoadedStorable(storable2, text, text2);
						global::Metro.Debug.Log("Processed storable {0} for player {1}.", new object[] { storable2, text });
						storable = storable2;
					}
				}
			}
		}
		return storable;
	}

	// Token: 0x06001E1D RID: 7709 RVA: 0x000CB040 File Offset: 0x000C9240
	private void LoadiCloudFiles()
	{
		using (this._auditTrail.OpenEvent("iCloudStorage.LoadiCloudFiles", null))
		{
			iCloudStorage.iCloudForEachFile(Marshal.GetFunctionPointerForDelegate<Action<string>>(new Action<string>(iCloudStorage.OnFileChangedDelegate)));
		}
		this._haveFilesChanged = false;
	}

	// Token: 0x1700078C RID: 1932
	// (get) Token: 0x06001E1E RID: 7710 RVA: 0x000CB09C File Offset: 0x000C929C
	private bool IsSignedIn
	{
		get
		{
			return !string.IsNullOrEmpty(this._userId);
		}
	}

	// Token: 0x1700078D RID: 1933
	// (get) Token: 0x06001E1F RID: 7711 RVA: 0x000CB0AC File Offset: 0x000C92AC
	private string iCloudUserCachePath
	{
		get
		{
			return Path.Combine(iCloudStorage.iCloudCachePath, this._userId);
		}
	}

	// Token: 0x1700078E RID: 1934
	// (get) Token: 0x06001E20 RID: 7712 RVA: 0x000CB0BE File Offset: 0x000C92BE
	private string ActiveCachePath
	{
		get
		{
			if (!this.IsSignedIn)
			{
				return iCloudStorage.UnsyncedCachePath;
			}
			return this.iCloudUserCachePath;
		}
	}

	// Token: 0x06001E21 RID: 7713 RVA: 0x000CB0D4 File Offset: 0x000C92D4
	private void SetStatusIssues(PersistentStorageServiceIssues issuesToSet)
	{
		PersistentStorageServiceIssues persistentStorageServiceIssues = this._status.issues | issuesToSet;
		if (persistentStorageServiceIssues != this._status.issues)
		{
			global::Metro.Debug.Log("Status issues changed from {0} to {1}.", new object[]
			{
				this._status.issues,
				persistentStorageServiceIssues
			});
			this._status.issues = persistentStorageServiceIssues;
			Action<PersistentStorageServiceStatus> statusChanged = this.StatusChanged;
			if (statusChanged == null)
			{
				return;
			}
			statusChanged(this._status);
		}
	}

	// Token: 0x06001E22 RID: 7714 RVA: 0x000CB14C File Offset: 0x000C934C
	private void ClearStatusIssues(PersistentStorageServiceIssues issuesToClear)
	{
		PersistentStorageServiceIssues persistentStorageServiceIssues = this._status.issues & ~issuesToClear;
		if (persistentStorageServiceIssues != this._status.issues)
		{
			global::Metro.Debug.Log("Status issues changed from {0} to {1}.", new object[]
			{
				this._status.issues,
				persistentStorageServiceIssues
			});
			this._status.issues = persistentStorageServiceIssues;
			Action<PersistentStorageServiceStatus> statusChanged = this.StatusChanged;
			if (statusChanged == null)
			{
				return;
			}
			statusChanged(this._status);
		}
	}

	// Token: 0x06001E23 RID: 7715 RVA: 0x000CB1C4 File Offset: 0x000C93C4
	private void OnInternetConnectivityChanged(InternetConnectivity connectivity)
	{
		using (this._auditTrail.OpenEvent("iCloudStorage.OnInternetConnectivityChanged", delegate(Dictionary<string, string> metadata)
		{
			metadata["connectivity"] = connectivity.ToString();
		}))
		{
			if (connectivity == InternetConnectivity.Disconnected)
			{
				this.SetStatusIssues(PersistentStorageServiceIssues.NotAvailable);
			}
		}
	}

	// Token: 0x06001E24 RID: 7716 RVA: 0x000CB228 File Offset: 0x000C9428
	private void OnUserChanged(string newUserId)
	{
		if (this._userId == newUserId && this._hasUserChanged)
		{
			return;
		}
		this._hasUserChanged = true;
		this._userId = newUserId;
		using (this._auditTrail.OpenEvent("iCloudStorage.OnUserChanged", delegate(Dictionary<string, string> metadata)
		{
			metadata["userId"] = (string.IsNullOrEmpty(newUserId) ? "none" : newUserId);
		}))
		{
			if (string.IsNullOrEmpty(this._userId))
			{
				global::Metro.Debug.Log("iCloud user disconnected.");
				this.SetStatusIssues(PersistentStorageServiceIssues.NotAuthenticated | PersistentStorageServiceIssues.NotAvailable);
			}
			else
			{
				global::Metro.Debug.Log("iCloud user connected with id {0}.", new object[] { this._userId });
				this.ClearStatusIssues(PersistentStorageServiceIssues.NotAuthenticated);
			}
		}
	}

	// Token: 0x06001E25 RID: 7717 RVA: 0x000CB2EC File Offset: 0x000C94EC
	private void OnFilesChanged()
	{
		global::Metro.Debug.Log("Data changed, processing new files.");
		this._haveFilesChanged = true;
		using (this._auditTrail.OpenEvent("iCloudStorage.OnFilesChanged", null))
		{
			this.ClearStatusIssues(PersistentStorageServiceIssues.NotAvailable);
		}
	}

	// Token: 0x06001E26 RID: 7718 RVA: 0x000CB340 File Offset: 0x000C9540
	private void OnLoadCompleted(bool didSucceed)
	{
		if (didSucceed)
		{
			global::Metro.Debug.Log("Load completed with no errors.");
		}
		else
		{
			global::Metro.Debug.Log("Load completed with errors. Until we hear otherwise, we will continue but parse data assuming the data we have from iCloud is non-canonical.");
		}
		this._hasLoadCompleted = true;
		this._wasLoadSuccessful = didSucceed;
		using (this._auditTrail.OpenEvent("iCloudStorage.OnLoadCompleted", delegate(Dictionary<string, string> metadata)
		{
			metadata["didSucceed"] = didSucceed.ToString();
		}))
		{
			if (didSucceed)
			{
				this.ClearStatusIssues(PersistentStorageServiceIssues.NotAvailable);
			}
			else
			{
				this.SetStatusIssues(PersistentStorageServiceIssues.NotAvailable);
			}
		}
	}

	// Token: 0x06001E27 RID: 7719 RVA: 0x000CB3DC File Offset: 0x000C95DC
	private void OnFileDeleted(string deletedFilename)
	{
		using (this._auditTrail.OpenEvent("iCloudStorage.OnFileDeleted", delegate(Dictionary<string, string> metadata)
		{
			metadata["filename"] = deletedFilename;
		}))
		{
			global::Metro.Debug.Log("File {0} has been deleted from the database.", new object[] { deletedFilename });
			string cachedFilepath = Path.Combine(this.ActiveCachePath, deletedFilename);
			bool didCacheDeleteSucceed = this._localCache.DeleteFile(cachedFilepath);
			if (!didCacheDeleteSucceed)
			{
				global::Metro.Debug.LogWarning("Failed to delete {0} from the iCloud cache.", new object[] { deletedFilename });
			}
			this._auditTrail.RecordEvent("iCloudCache.DeleteFile", delegate(Dictionary<string, string> metadata)
			{
				metadata["filepath"] = cachedFilepath;
				metadata["didSucceed"] = didCacheDeleteSucceed.ToString();
			});
			string text;
			string text2;
			IStorableTypeHandler handlerForFilename = this._storableTypeHandlerRegistry.GetHandlerForFilename(deletedFilename, out text, out text2);
			if (handlerForFilename == null)
			{
				global::Metro.Debug.Log("Unable to determine the file's type from the name; ignoring.");
			}
			else
			{
				handlerForFilename.ProcessDeletedStorable(text, text2);
				this.ClearStatusIssues(PersistentStorageServiceIssues.NotAvailable);
			}
		}
	}

	// Token: 0x06001E28 RID: 7720 RVA: 0x000CB4F0 File Offset: 0x000C96F0
	private void OnUserMessageChanged(string messageStringKey)
	{
		global::Metro.Debug.Log("Received message {0}.", new object[] { messageStringKey });
		using (this._auditTrail.OpenEvent("iCloudStorage.OnUserMessageChanged", delegate(Dictionary<string, string> metadata)
		{
			metadata["message"] = messageStringKey;
		}))
		{
			if (string.IsNullOrEmpty(messageStringKey))
			{
				this.ClearStatusIssues(PersistentStorageServiceIssues.NotAvailable);
				if (!string.IsNullOrEmpty(this._status.messageKey))
				{
					this._status.messageKey = null;
					Action<PersistentStorageServiceStatus> statusChanged = this.StatusChanged;
					if (statusChanged != null)
					{
						statusChanged(this._status);
					}
				}
			}
			else if (messageStringKey != this._status.messageKey)
			{
				this._status.messageKey = messageStringKey;
				Action<PersistentStorageServiceStatus> statusChanged2 = this.StatusChanged;
				if (statusChanged2 != null)
				{
					statusChanged2(this._status);
				}
			}
		}
	}

	// Token: 0x06001E29 RID: 7721 RVA: 0x000CB5E8 File Offset: 0x000C97E8
	private void OnFileChanged(string filename)
	{
		using (this._auditTrail.OpenEvent("iCloudStorage.OnFileChanged", delegate(Dictionary<string, string> metadata)
		{
			metadata["filename"] = filename;
		}))
		{
			global::Metro.Debug.Log("Attempting to load iCloud file '{0}'.", new object[] { filename });
			iCloudStorage.iCloudMarkCurrentVersionAsDownloaded(filename);
			string text;
			string text2;
			IStorableTypeHandler handlerForFilename = this._storableTypeHandlerRegistry.GetHandlerForFilename(filename, out text, out text2);
			if (handlerForFilename == null)
			{
				global::Metro.Debug.Log("Unable to determine the file's type from the name; ignoring.");
			}
			else
			{
				int num = 0;
				if (!iCloudStorage.iCloudReadFile(filename, IntPtr.Zero, ref num))
				{
					global::Metro.Debug.LogWarning("Could not determine the file's length.", Array.Empty<object>());
				}
				else if (num <= 0)
				{
					global::Metro.Debug.LogWarning("File had invalid length {0}.", new object[] { num });
				}
				else
				{
					byte[] array = new byte[num];
					GCHandle gchandle = GCHandle.Alloc(array, GCHandleType.Pinned);
					int num2 = num;
					bool flag = iCloudStorage.iCloudReadFile(filename, gchandle.AddrOfPinnedObject(), ref num2);
					gchandle.Free();
					if (!flag)
					{
						global::Metro.Debug.LogWarning("Failed to read file from iCloud.", Array.Empty<object>());
					}
					else
					{
						if (num2 != num)
						{
							global::Metro.Debug.LogWarning("We were expecting to read {0} bytes, but only read {0}.", new object[] { num, num2 });
							Array.Resize<byte>(ref array, num2);
						}
						IStorable storable = handlerForFilename.Load(array);
						if (storable == null)
						{
							global::Metro.Debug.LogWarning("Failed to import storable.", Array.Empty<object>());
						}
						else
						{
							storable.IsAuthoritative = true;
							global::Metro.Debug.Log("Processing storable {0} with player id {1} and device id {2}.", new object[] { storable, text, text2 });
							handlerForFilename.ProcessLoadedStorable(storable, text, text2);
						}
					}
				}
			}
		}
	}

	// Token: 0x06001E2A RID: 7722 RVA: 0x000CB7B0 File Offset: 0x000C99B0
	private void OnFileStored(string filename)
	{
		global::Metro.Debug.Log("File {0} was stored successfully.", new object[] { filename });
		using (this._auditTrail.OpenEvent("iCloudStorage.OnFileStored", delegate(Dictionary<string, string> metadata)
		{
			metadata["filename"] = filename;
		}))
		{
			List<NamedStoreCompleted> list;
			if (this._storeCallbacks.TryGetValue(filename, out list))
			{
				foreach (NamedStoreCompleted namedStoreCompleted in list)
				{
					namedStoreCompleted(filename, StoreOperationResult.Succeeded);
				}
				this._storeCallbacks.Remove(filename);
			}
			this.ClearStatusIssues(PersistentStorageServiceIssues.NotAvailable);
		}
	}

	// Token: 0x06001E2B RID: 7723 RVA: 0x000CB88C File Offset: 0x000C9A8C
	private void OnFileQueriedForDeletion(string filename)
	{
		string text;
		string text2;
		if (this._storableTypeHandlerRegistry.IsFilenameRecognized(filename, out text, out text2) && text == this._playerIdToDelete)
		{
			global::Metro.Debug.Log("Deleting file {0} associated with player {1}.", new object[] { filename, this._playerIdToDelete });
			this._filenamesToDelete.Add(filename);
		}
	}

	// Token: 0x06001E2C RID: 7724 RVA: 0x000CB8E2 File Offset: 0x000C9AE2
	[MonoPInvokeCallback(typeof(Action<string>))]
	private static void OnFileChangedDelegate(string filename)
	{
		iCloudStorage instance = iCloudStorage.Instance;
		if (instance == null)
		{
			return;
		}
		instance.OnFileChanged(filename);
	}

	// Token: 0x06001E2D RID: 7725 RVA: 0x000CB8F4 File Offset: 0x000C9AF4
	[MonoPInvokeCallback(typeof(Action<string>))]
	private static void OnFileQueriedForDeletionDelegate(string filename)
	{
		iCloudStorage instance = iCloudStorage.Instance;
		if (instance == null)
		{
			return;
		}
		instance.OnFileQueriedForDeletion(filename);
	}

	// Token: 0x06001E2E RID: 7726 RVA: 0x00003D18 File Offset: 0x00001F18
	private static bool iCloudWriteFile(string filename, IntPtr data, int dataLength)
	{
		return false;
	}

	// Token: 0x06001E2F RID: 7727 RVA: 0x00003D18 File Offset: 0x00001F18
	private static int iCloudForEachFile(IntPtr fileHandler)
	{
		return 0;
	}

	// Token: 0x06001E30 RID: 7728 RVA: 0x00003D18 File Offset: 0x00001F18
	private static int iCloudForEachChangedFile(IntPtr fileHandler)
	{
		return 0;
	}

	// Token: 0x06001E31 RID: 7729 RVA: 0x00003D18 File Offset: 0x00001F18
	private static bool iCloudMarkCurrentVersionAsDownloaded(string filename)
	{
		return false;
	}

	// Token: 0x06001E32 RID: 7730 RVA: 0x00003D18 File Offset: 0x00001F18
	private static bool iCloudReadFile(string filename, IntPtr data, ref int dataLength)
	{
		return false;
	}

	// Token: 0x06001E33 RID: 7731 RVA: 0x0000F230 File Offset: 0x0000D430
	private static bool iCloudDeleteFile(string filename)
	{
		return true;
	}

	// Token: 0x04001497 RID: 5271
	private PersistentStorageServiceStatus _status;

	// Token: 0x04001498 RID: 5272
	private bool _hasConnected;

	// Token: 0x04001499 RID: 5273
	private bool _isInitialLoadRequested;

	// Token: 0x0400149A RID: 5274
	private bool _hasInitialLoadCompleted;

	// Token: 0x0400149B RID: 5275
	private Action _loadCallback;

	// Token: 0x0400149C RID: 5276
	private bool _haveFilesChanged;

	// Token: 0x0400149D RID: 5277
	private bool _hasLoadCompleted;

	// Token: 0x0400149E RID: 5278
	private bool _wasLoadSuccessful;

	// Token: 0x0400149F RID: 5279
	private string _userId;

	// Token: 0x040014A0 RID: 5280
	private bool _hasUserChanged;

	// Token: 0x040014A1 RID: 5281
	private string _playerIdToDelete;

	// Token: 0x040014A2 RID: 5282
	private readonly List<string> _filenamesToDelete = new List<string>();

	// Token: 0x040014A3 RID: 5283
	private readonly Dictionary<string, List<NamedStoreCompleted>> _storeCallbacks = new Dictionary<string, List<NamedStoreCompleted>>();

	// Token: 0x040014A4 RID: 5284
	private iCloudKernel _kernel = iCloudKernel.Instance;

	// Token: 0x040014A5 RID: 5285
	private AppleReachability _reachability = AppleReachability.Instance;

	// Token: 0x040014A6 RID: 5286
	private StorableTypeHandlerRegistry _storableTypeHandlerRegistry = StorableTypeHandlerRegistry.Instance;

	// Token: 0x040014A7 RID: 5287
	private IiCloudCache _localCache = new iCloudFileCache();

	// Token: 0x040014A8 RID: 5288
	private readonly global::Metro.Debug.StorageAuditTrail _auditTrail = global::Metro.Debug.StorageAuditTrail.Instance;

	// Token: 0x040014A9 RID: 5289
	private static string UnsyncedCachePath = "players/local";

	// Token: 0x040014AA RID: 5290
	private static string iCloudCachePath = "players/iCloud";

	// Token: 0x040014AB RID: 5291
	private static float ConnectionTimeout = 15f;

	// Token: 0x040014AC RID: 5292
	private static iCloudStorage Instance;
}
