using System;
using Unity.Collections;

namespace UnityEngine
{
	// Token: 0x020000E3 RID: 227
	internal struct TransformDispatchData : IDisposable
	{
		// Token: 0x06000542 RID: 1346 RVA: 0x0000D934 File Offset: 0x0000BB34
		public void Dispose()
		{
			this.transformedID.Dispose();
			this.parentID.Dispose();
			this.localToWorldMatrices.Dispose();
			this.positions.Dispose();
			this.rotations.Dispose();
			this.scales.Dispose();
		}

		// Token: 0x0400047A RID: 1146
		public NativeArray<int> transformedID;

		// Token: 0x0400047B RID: 1147
		public NativeArray<int> parentID;

		// Token: 0x0400047C RID: 1148
		public NativeArray<Matrix4x4> localToWorldMatrices;

		// Token: 0x0400047D RID: 1149
		public NativeArray<Vector3> positions;

		// Token: 0x0400047E RID: 1150
		public NativeArray<Quaternion> rotations;

		// Token: 0x0400047F RID: 1151
		public NativeArray<Vector3> scales;
	}
}
