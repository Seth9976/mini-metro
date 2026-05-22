using System;
using System.Collections.Generic;
using System.IO;
using Metro;
using UnityEngine;

// Token: 0x020002AE RID: 686
public class iCloudFileCache : IiCloudCache
{
	// Token: 0x06001DD7 RID: 7639 RVA: 0x000C96A0 File Offset: 0x000C78A0
	public byte[] ReadFile(string filepath)
	{
		byte[] array;
		try
		{
			array = File.ReadAllBytes(this.GetAbsolutePath(filepath));
		}
		catch (Exception ex)
		{
			global::Metro.Debug.LogWarning("[iCloudFileCache] Unable to read from {0}.\n{1}", new object[] { filepath, ex });
			array = null;
		}
		return array;
	}

	// Token: 0x06001DD8 RID: 7640 RVA: 0x000C96EC File Offset: 0x000C78EC
	public bool WriteFile(string filepath, byte[] data)
	{
		string absolutePath = this.GetAbsolutePath(filepath);
		string directoryName = Path.GetDirectoryName(absolutePath);
		if (!string.IsNullOrEmpty(directoryName))
		{
			try
			{
				global::System.IO.Directory.CreateDirectory(directoryName);
			}
			catch (Exception ex)
			{
				global::Metro.Debug.LogWarning("[iCloudFileCache] Unable to create directory {0}.\n{1}", new object[] { directoryName, ex });
			}
		}
		try
		{
			File.WriteAllBytes(absolutePath, data);
		}
		catch (Exception ex2)
		{
			global::Metro.Debug.LogWarning("[iCloudFileCache] Unable to write to {0}.\n{1}", new object[] { absolutePath, ex2 });
			return false;
		}
		return true;
	}

	// Token: 0x06001DD9 RID: 7641 RVA: 0x000C977C File Offset: 0x000C797C
	public bool HasSpaceToWriteFile(string filepath, int dataLength, out int bytesNeededToDelete)
	{
		bytesNeededToDelete = 0;
		return true;
	}

	// Token: 0x06001DDA RID: 7642 RVA: 0x000C9784 File Offset: 0x000C7984
	public IEnumerable<string> GetFilenamesInDirectory(string directory)
	{
		List<string> list = new List<string>();
		try
		{
			string absolutePath = this.GetAbsolutePath(directory);
			if (!global::System.IO.Directory.Exists(absolutePath))
			{
				global::Metro.Debug.Log("[iCloudFileCache] Directory {0} does not exist yet.", new object[] { absolutePath });
				return list;
			}
			global::Metro.Debug.Log("[iCloudFileCache] Enumerating files in directory {0}.", new object[] { absolutePath });
			foreach (string text in global::System.IO.Directory.EnumerateFiles(absolutePath))
			{
				string fileName = Path.GetFileName(text);
				global::Metro.Debug.Log("[iCloudFileCache] Found file {0}.", new object[] { fileName });
				list.Add(Path.GetFileName(text));
			}
		}
		catch (Exception ex)
		{
			global::Metro.Debug.LogWarning("[iCloudFileCache] Unable to enumerate files in {0}.\n{1}", new object[] { directory, ex });
		}
		return list;
	}

	// Token: 0x06001DDB RID: 7643 RVA: 0x000C986C File Offset: 0x000C7A6C
	public IEnumerable<string> GetDirectoriesInDirectory(string directory)
	{
		List<string> list = new List<string>();
		try
		{
			foreach (string text in global::System.IO.Directory.EnumerateDirectories(this.GetAbsolutePath(directory)))
			{
				string fileName = Path.GetFileName(text);
				if (!string.IsNullOrEmpty(fileName) && !list.Contains(fileName))
				{
					list.Add(fileName);
				}
			}
		}
		catch (Exception ex)
		{
			global::Metro.Debug.LogWarning("[iCloudFileCache] Unable to enumerate directories in {0}.\n{1}", new object[] { directory, ex });
		}
		return list;
	}

	// Token: 0x06001DDC RID: 7644 RVA: 0x000C9908 File Offset: 0x000C7B08
	public int GetFileSize(string filepath)
	{
		int num;
		try
		{
			long length = new FileInfo(this.GetAbsolutePath(filepath)).Length;
			num = ((length > 2147483647L) ? int.MaxValue : ((int)length));
		}
		catch (Exception)
		{
			num = 0;
		}
		return num;
	}

	// Token: 0x06001DDD RID: 7645 RVA: 0x000C9954 File Offset: 0x000C7B54
	public bool MoveFile(string filepath, string directory)
	{
		string absolutePath = this.GetAbsolutePath(directory);
		if (string.IsNullOrEmpty(absolutePath))
		{
			global::Metro.Debug.LogWarning("[iCloudFileCache] Could not move file at {0} to {1}.", new object[] { filepath, directory });
			return false;
		}
		try
		{
			global::System.IO.Directory.CreateDirectory(absolutePath);
		}
		catch (Exception ex)
		{
			global::Metro.Debug.LogWarning("[iCloudFileCache] Unable to create directory {0}.\n{1}", new object[] { absolutePath, ex });
		}
		string fileName = Path.GetFileName(filepath);
		if (string.IsNullOrEmpty(fileName))
		{
			global::Metro.Debug.LogWarning("[iCloudFileCache] Could not extract filename from filepath {0}.", new object[] { filepath });
			return false;
		}
		string absolutePath2 = this.GetAbsolutePath(filepath);
		try
		{
			string text = Path.Combine(absolutePath, fileName);
			File.Move(absolutePath2, text);
			global::Metro.Debug.Log("[iCloudFileCache] Moved file {0} to {1}.", new object[] { absolutePath2, text });
			return true;
		}
		catch (Exception ex2)
		{
			global::Metro.Debug.LogWarning("[iCloudFileCache] Unable to move file {0} to {1}.\n{2}", new object[] { absolutePath2, directory, ex2 });
		}
		return false;
	}

	// Token: 0x06001DDE RID: 7646 RVA: 0x000C9A50 File Offset: 0x000C7C50
	public bool DeleteFile(string filepath)
	{
		string absolutePath = this.GetAbsolutePath(filepath);
		try
		{
			File.Delete(absolutePath);
			global::Metro.Debug.Log("[iCloudFileCache] Deleted file at {0}.", new object[] { absolutePath });
			return true;
		}
		catch (Exception ex)
		{
			global::Metro.Debug.LogWarning("[iCloudFileCache] Unable to delete file at {0}.\n{1}", new object[] { absolutePath, ex });
		}
		return false;
	}

	// Token: 0x06001DDF RID: 7647 RVA: 0x000C9AB4 File Offset: 0x000C7CB4
	public void CopyNewFilesInDirectory(string sourceDirectory, string destinationDirectory)
	{
		string absolutePath = this.GetAbsolutePath(sourceDirectory);
		string absolutePath2 = this.GetAbsolutePath(destinationDirectory);
		global::Metro.Debug.Log("[iCloudFileCache] Copying all files from {0} to {1}.", new object[] { absolutePath, absolutePath2 });
		if (!global::System.IO.Directory.Exists(absolutePath))
		{
			return;
		}
		try
		{
			bool flag = false;
			using (IEnumerator<string> enumerator = global::System.IO.Directory.EnumerateFiles(absolutePath).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string sourceFilepath = enumerator.Current;
					string fileName = Path.GetFileName(sourceFilepath);
					string destinationFilepath = Path.Combine(absolutePath2, fileName);
					if (File.Exists(destinationFilepath))
					{
						global::Metro.Debug.Log("[iCloudFileCache] Skipping {0}, because it already exists in the destination directory.", new object[] { fileName });
					}
					else
					{
						if (!flag)
						{
							flag = true;
							global::System.IO.Directory.CreateDirectory(absolutePath2);
						}
						File.Copy(sourceFilepath, destinationFilepath, false);
						global::Metro.Debug.Log("[iCloudFileCache] Copied file {0} to {1}.", new object[] { sourceFilepath, destinationFilepath });
						this._auditTrail.RecordEvent("iCloudFileCache.CopyFile", delegate(Dictionary<string, string> metadata)
						{
							metadata["fromFilepath"] = sourceFilepath;
							metadata["toFilepath"] = destinationFilepath;
						});
					}
				}
			}
		}
		catch (Exception ex)
		{
			global::Metro.Debug.LogWarning("[iCloudFileCache] Failed to copy files.\n{0}", new object[] { ex });
		}
	}

	// Token: 0x06001DE0 RID: 7648 RVA: 0x000C9C0C File Offset: 0x000C7E0C
	private string GetAbsolutePath(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return Application.persistentDataPath;
		}
		return Path.Combine(Application.persistentDataPath, path);
	}

	// Token: 0x04001484 RID: 5252
	private readonly global::Metro.Debug.StorageAuditTrail _auditTrail = global::Metro.Debug.StorageAuditTrail.Instance;
}
