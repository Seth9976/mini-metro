using System;

namespace System.Net
{
	// Token: 0x02000410 RID: 1040
	[Flags]
	internal enum FtpMethodFlags
	{
		// Token: 0x04000FF0 RID: 4080
		None = 0,
		// Token: 0x04000FF1 RID: 4081
		IsDownload = 1,
		// Token: 0x04000FF2 RID: 4082
		IsUpload = 2,
		// Token: 0x04000FF3 RID: 4083
		TakesParameter = 4,
		// Token: 0x04000FF4 RID: 4084
		MayTakeParameter = 8,
		// Token: 0x04000FF5 RID: 4085
		DoesNotTakeParameter = 16,
		// Token: 0x04000FF6 RID: 4086
		ParameterIsDirectory = 32,
		// Token: 0x04000FF7 RID: 4087
		ShouldParseForResponseUri = 64,
		// Token: 0x04000FF8 RID: 4088
		HasHttpCommand = 128,
		// Token: 0x04000FF9 RID: 4089
		MustChangeWorkingDirectoryToPath = 256
	}
}
