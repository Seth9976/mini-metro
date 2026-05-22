using System;

namespace System.Threading.Tasks
{
	// Token: 0x020002A6 RID: 678
	[Flags]
	internal enum InternalTaskOptions
	{
		// Token: 0x04000C1B RID: 3099
		None = 0,
		// Token: 0x04000C1C RID: 3100
		InternalOptionsMask = 65280,
		// Token: 0x04000C1D RID: 3101
		ContinuationTask = 512,
		// Token: 0x04000C1E RID: 3102
		PromiseTask = 1024,
		// Token: 0x04000C1F RID: 3103
		LazyCancellation = 4096,
		// Token: 0x04000C20 RID: 3104
		QueuedByRuntime = 8192,
		// Token: 0x04000C21 RID: 3105
		DoNotDispose = 16384
	}
}
