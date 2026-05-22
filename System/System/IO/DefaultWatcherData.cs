using System;
using System.Collections.Generic;

namespace System.IO
{
	// Token: 0x020003A4 RID: 932
	internal class DefaultWatcherData
	{
		// Token: 0x04000D51 RID: 3409
		public FileSystemWatcher FSW;

		// Token: 0x04000D52 RID: 3410
		public string Directory;

		// Token: 0x04000D53 RID: 3411
		public string FileMask;

		// Token: 0x04000D54 RID: 3412
		public bool IncludeSubdirs;

		// Token: 0x04000D55 RID: 3413
		public bool Enabled;

		// Token: 0x04000D56 RID: 3414
		public bool NoWildcards;

		// Token: 0x04000D57 RID: 3415
		public DateTime DisabledTime;

		// Token: 0x04000D58 RID: 3416
		public object FilesLock = new object();

		// Token: 0x04000D59 RID: 3417
		public Dictionary<string, FileData> Files;
	}
}
