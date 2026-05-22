using System;
using Unity.Jobs;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x0200026D RID: 621
	[NativeHeader("Runtime/Camera/BatchRendererGroup.h")]
	[UsedByNativeCode]
	internal struct BatchRendererCullingOutput
	{
		// Token: 0x040006EC RID: 1772
		public JobHandle cullingJobsFence;

		// Token: 0x040006ED RID: 1773
		public Matrix4x4 localToWorldMatrix;

		// Token: 0x040006EE RID: 1774
		public unsafe Plane* cullingPlanes;

		// Token: 0x040006EF RID: 1775
		public int cullingPlaneCount;

		// Token: 0x040006F0 RID: 1776
		public int receiverPlaneOffset;

		// Token: 0x040006F1 RID: 1777
		public int receiverPlaneCount;

		// Token: 0x040006F2 RID: 1778
		public unsafe CullingSplit* cullingSplits;

		// Token: 0x040006F3 RID: 1779
		public int cullingSplitCount;

		// Token: 0x040006F4 RID: 1780
		public BatchCullingViewType viewType;

		// Token: 0x040006F5 RID: 1781
		public BatchCullingProjectionType projectionType;

		// Token: 0x040006F6 RID: 1782
		public BatchCullingFlags cullingFlags;

		// Token: 0x040006F7 RID: 1783
		public ulong viewID;

		// Token: 0x040006F8 RID: 1784
		public uint cullingLayerMask;

		// Token: 0x040006F9 RID: 1785
		public ulong sceneCullingMask;

		// Token: 0x040006FA RID: 1786
		public unsafe BatchCullingOutputDrawCommands* drawCommands;
	}
}
