using System;
using System.Collections;

namespace System.IO
{
	// Token: 0x020003AC RID: 940
	internal class FAMData
	{
		// Token: 0x04000D71 RID: 3441
		public FileSystemWatcher FSW;

		// Token: 0x04000D72 RID: 3442
		public string Directory;

		// Token: 0x04000D73 RID: 3443
		public string FileMask;

		// Token: 0x04000D74 RID: 3444
		public bool IncludeSubdirs;

		// Token: 0x04000D75 RID: 3445
		public bool Enabled;

		// Token: 0x04000D76 RID: 3446
		public FAMRequest Request;

		// Token: 0x04000D77 RID: 3447
		public Hashtable SubDirs;
	}
}
