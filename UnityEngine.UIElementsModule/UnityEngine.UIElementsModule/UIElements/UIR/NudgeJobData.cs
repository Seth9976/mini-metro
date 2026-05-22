using System;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003C2 RID: 962
	internal struct NudgeJobData
	{
		// Token: 0x04000D6B RID: 3435
		public IntPtr src;

		// Token: 0x04000D6C RID: 3436
		public IntPtr dst;

		// Token: 0x04000D6D RID: 3437
		public int count;

		// Token: 0x04000D6E RID: 3438
		public IntPtr closingSrc;

		// Token: 0x04000D6F RID: 3439
		public IntPtr closingDst;

		// Token: 0x04000D70 RID: 3440
		public int closingCount;

		// Token: 0x04000D71 RID: 3441
		public Matrix4x4 transform;

		// Token: 0x04000D72 RID: 3442
		public int vertsBeforeUVDisplacement;

		// Token: 0x04000D73 RID: 3443
		public int vertsAfterUVDisplacement;
	}
}
