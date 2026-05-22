using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000246 RID: 582
	[Flags]
	internal enum RenderHints
	{
		// Token: 0x04000763 RID: 1891
		None = 0,
		// Token: 0x04000764 RID: 1892
		GroupTransform = 1,
		// Token: 0x04000765 RID: 1893
		BoneTransform = 2,
		// Token: 0x04000766 RID: 1894
		ClipWithScissors = 4,
		// Token: 0x04000767 RID: 1895
		MaskContainer = 8,
		// Token: 0x04000768 RID: 1896
		DynamicColor = 16,
		// Token: 0x04000769 RID: 1897
		DirtyOffset = 5,
		// Token: 0x0400076A RID: 1898
		DirtyGroupTransform = 32,
		// Token: 0x0400076B RID: 1899
		DirtyBoneTransform = 64,
		// Token: 0x0400076C RID: 1900
		DirtyClipWithScissors = 128,
		// Token: 0x0400076D RID: 1901
		DirtyMaskContainer = 256,
		// Token: 0x0400076E RID: 1902
		DirtyDynamicColor = 512,
		// Token: 0x0400076F RID: 1903
		DirtyAll = 992
	}
}
