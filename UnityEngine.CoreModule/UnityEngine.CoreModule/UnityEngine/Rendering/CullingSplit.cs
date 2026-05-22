using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x0200026A RID: 618
	[UsedByNativeCode]
	[NativeHeader("Runtime/Camera/BatchRendererGroup.h")]
	public struct CullingSplit
	{
		// Token: 0x040006D7 RID: 1751
		public Vector3 sphereCenter;

		// Token: 0x040006D8 RID: 1752
		public float sphereRadius;

		// Token: 0x040006D9 RID: 1753
		public int cullingPlaneOffset;

		// Token: 0x040006DA RID: 1754
		public int cullingPlaneCount;

		// Token: 0x040006DB RID: 1755
		public float cascadeBlendCullingFactor;

		// Token: 0x040006DC RID: 1756
		public float nearPlane;

		// Token: 0x040006DD RID: 1757
		public Matrix4x4 cullingMatrix;
	}
}
