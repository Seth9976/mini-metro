using System;
using UnityEngine.Bindings;

namespace Unity.IO.LowLevel.Unsafe
{
	// Token: 0x02000030 RID: 48
	[NativeHeader("Runtime/File/AsyncReadManagerMetrics.h")]
	public enum ProcessingState
	{
		// Token: 0x0400008C RID: 140
		Unknown,
		// Token: 0x0400008D RID: 141
		InQueue,
		// Token: 0x0400008E RID: 142
		Reading,
		// Token: 0x0400008F RID: 143
		Completed,
		// Token: 0x04000090 RID: 144
		Failed,
		// Token: 0x04000091 RID: 145
		Canceled
	}
}
