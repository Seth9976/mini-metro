using System;

namespace System.Net
{
	// Token: 0x0200040F RID: 1039
	internal enum FtpOperation
	{
		// Token: 0x04000FE1 RID: 4065
		DownloadFile,
		// Token: 0x04000FE2 RID: 4066
		ListDirectory,
		// Token: 0x04000FE3 RID: 4067
		ListDirectoryDetails,
		// Token: 0x04000FE4 RID: 4068
		UploadFile,
		// Token: 0x04000FE5 RID: 4069
		UploadFileUnique,
		// Token: 0x04000FE6 RID: 4070
		AppendFile,
		// Token: 0x04000FE7 RID: 4071
		DeleteFile,
		// Token: 0x04000FE8 RID: 4072
		GetDateTimestamp,
		// Token: 0x04000FE9 RID: 4073
		GetFileSize,
		// Token: 0x04000FEA RID: 4074
		Rename,
		// Token: 0x04000FEB RID: 4075
		MakeDirectory,
		// Token: 0x04000FEC RID: 4076
		RemoveDirectory,
		// Token: 0x04000FED RID: 4077
		PrintWorkingDirectory,
		// Token: 0x04000FEE RID: 4078
		Other
	}
}
