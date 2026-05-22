using System;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003C3 RID: 963
	internal struct ConvertMeshJobData
	{
		// Token: 0x04000D74 RID: 3444
		public IntPtr vertSrc;

		// Token: 0x04000D75 RID: 3445
		public IntPtr vertDst;

		// Token: 0x04000D76 RID: 3446
		public int vertCount;

		// Token: 0x04000D77 RID: 3447
		public Matrix4x4 transform;

		// Token: 0x04000D78 RID: 3448
		public int transformUVs;

		// Token: 0x04000D79 RID: 3449
		public Color32 xformClipPages;

		// Token: 0x04000D7A RID: 3450
		public Color32 ids;

		// Token: 0x04000D7B RID: 3451
		public Color32 addFlags;

		// Token: 0x04000D7C RID: 3452
		public Color32 opacityPage;

		// Token: 0x04000D7D RID: 3453
		public Color32 textCoreSettingsPage;

		// Token: 0x04000D7E RID: 3454
		public int isText;

		// Token: 0x04000D7F RID: 3455
		public float textureId;

		// Token: 0x04000D80 RID: 3456
		public IntPtr indexSrc;

		// Token: 0x04000D81 RID: 3457
		public IntPtr indexDst;

		// Token: 0x04000D82 RID: 3458
		public int indexCount;

		// Token: 0x04000D83 RID: 3459
		public int indexOffset;

		// Token: 0x04000D84 RID: 3460
		public int flipIndices;
	}
}
