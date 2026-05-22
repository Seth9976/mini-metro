using System;
using Unity.Collections;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x0200026B RID: 619
	[UsedByNativeCode]
	[NativeHeader("Runtime/Camera/BatchRendererGroup.h")]
	public struct BatchCullingContext
	{
		// Token: 0x060008F2 RID: 2290 RVA: 0x00014F24 File Offset: 0x00013124
		internal BatchCullingContext(NativeArray<Plane> inCullingPlanes, NativeArray<CullingSplit> inCullingSplits, LODParameters inLodParameters, Matrix4x4 inLocalToWorldMatrix, BatchCullingViewType inViewType, BatchCullingProjectionType inProjectionType, BatchCullingFlags inBatchCullingFlags, ulong inViewID, uint inCullingLayerMask, ulong inSceneCullingMask, int inReceiverPlaneOffset, int inReceiverPlaneCount)
		{
			this.cullingPlanes = inCullingPlanes;
			this.cullingSplits = inCullingSplits;
			this.lodParameters = inLodParameters;
			this.localToWorldMatrix = inLocalToWorldMatrix;
			this.viewType = inViewType;
			this.projectionType = inProjectionType;
			this.cullingFlags = inBatchCullingFlags;
			this.viewID = new BatchPackedCullingViewID
			{
				handle = inViewID
			};
			this.cullingLayerMask = inCullingLayerMask;
			this.sceneCullingMask = inSceneCullingMask;
			this.receiverPlaneOffset = inReceiverPlaneOffset;
			this.receiverPlaneCount = inReceiverPlaneCount;
			this.isOrthographic = 0;
		}

		// Token: 0x040006DE RID: 1758
		public readonly NativeArray<Plane> cullingPlanes;

		// Token: 0x040006DF RID: 1759
		public readonly NativeArray<CullingSplit> cullingSplits;

		// Token: 0x040006E0 RID: 1760
		public readonly LODParameters lodParameters;

		// Token: 0x040006E1 RID: 1761
		public readonly Matrix4x4 localToWorldMatrix;

		// Token: 0x040006E2 RID: 1762
		public readonly BatchCullingViewType viewType;

		// Token: 0x040006E3 RID: 1763
		public readonly BatchCullingProjectionType projectionType;

		// Token: 0x040006E4 RID: 1764
		public readonly BatchCullingFlags cullingFlags;

		// Token: 0x040006E5 RID: 1765
		public readonly BatchPackedCullingViewID viewID;

		// Token: 0x040006E6 RID: 1766
		public readonly uint cullingLayerMask;

		// Token: 0x040006E7 RID: 1767
		public readonly ulong sceneCullingMask;

		// Token: 0x040006E8 RID: 1768
		[Obsolete("BatchCullingContext.isOrthographic is deprecated. Use BatchCullingContext.projectionType instead.")]
		public readonly byte isOrthographic;

		// Token: 0x040006E9 RID: 1769
		public readonly int receiverPlaneOffset;

		// Token: 0x040006EA RID: 1770
		public readonly int receiverPlaneCount;
	}
}
