using System;
using System.Collections.Generic;

// Token: 0x020002C1 RID: 705
public interface IiCloudCache
{
	// Token: 0x06001E53 RID: 7763
	byte[] ReadFile(string filepath);

	// Token: 0x06001E54 RID: 7764
	bool WriteFile(string filepath, byte[] data);

	// Token: 0x06001E55 RID: 7765
	bool HasSpaceToWriteFile(string filepath, int dataLength, out int bytesNeededToDelete);

	// Token: 0x06001E56 RID: 7766
	IEnumerable<string> GetFilenamesInDirectory(string directory);

	// Token: 0x06001E57 RID: 7767
	IEnumerable<string> GetDirectoriesInDirectory(string directory);

	// Token: 0x06001E58 RID: 7768
	int GetFileSize(string filepath);

	// Token: 0x06001E59 RID: 7769
	bool MoveFile(string filepath, string directory);

	// Token: 0x06001E5A RID: 7770
	bool DeleteFile(string filepath);

	// Token: 0x06001E5B RID: 7771
	void CopyNewFilesInDirectory(string sourceDirectory, string destinationDirectory);
}
