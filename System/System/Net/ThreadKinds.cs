using System;

namespace System.Net
{
	// Token: 0x020004B3 RID: 1203
	[Flags]
	internal enum ThreadKinds
	{
		// Token: 0x040013D3 RID: 5075
		Unknown = 0,
		// Token: 0x040013D4 RID: 5076
		User = 1,
		// Token: 0x040013D5 RID: 5077
		System = 2,
		// Token: 0x040013D6 RID: 5078
		Sync = 4,
		// Token: 0x040013D7 RID: 5079
		Async = 8,
		// Token: 0x040013D8 RID: 5080
		Timer = 16,
		// Token: 0x040013D9 RID: 5081
		CompletionPort = 32,
		// Token: 0x040013DA RID: 5082
		Worker = 64,
		// Token: 0x040013DB RID: 5083
		Finalization = 128,
		// Token: 0x040013DC RID: 5084
		Other = 256,
		// Token: 0x040013DD RID: 5085
		OwnerMask = 3,
		// Token: 0x040013DE RID: 5086
		SyncMask = 12,
		// Token: 0x040013DF RID: 5087
		SourceMask = 496,
		// Token: 0x040013E0 RID: 5088
		SafeSources = 352,
		// Token: 0x040013E1 RID: 5089
		ThreadPool = 96
	}
}
