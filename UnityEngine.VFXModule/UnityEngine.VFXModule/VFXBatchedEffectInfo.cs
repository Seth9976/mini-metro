using System;
using UnityEngine.Scripting;

namespace UnityEngine.VFX
{
	// Token: 0x02000005 RID: 5
	[RequiredByNativeCode]
	public struct VFXBatchedEffectInfo
	{
		// Token: 0x04000008 RID: 8
		public VisualEffectAsset vfxAsset;

		// Token: 0x04000009 RID: 9
		public uint activeBatchCount;

		// Token: 0x0400000A RID: 10
		public uint inactiveBatchCount;

		// Token: 0x0400000B RID: 11
		public uint activeInstanceCount;

		// Token: 0x0400000C RID: 12
		public uint unbatchedInstanceCount;

		// Token: 0x0400000D RID: 13
		public uint totalInstanceCapacity;

		// Token: 0x0400000E RID: 14
		public uint maxInstancePerBatchCapacity;

		// Token: 0x0400000F RID: 15
		public ulong totalGPUSizeInBytes;

		// Token: 0x04000010 RID: 16
		public ulong totalCPUSizeInBytes;
	}
}
