using System;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003D6 RID: 982
	[Flags]
	internal enum RenderDataDirtyTypes
	{
		// Token: 0x04000E00 RID: 3584
		None = 0,
		// Token: 0x04000E01 RID: 3585
		Transform = 1,
		// Token: 0x04000E02 RID: 3586
		ClipRectSize = 2,
		// Token: 0x04000E03 RID: 3587
		Clipping = 4,
		// Token: 0x04000E04 RID: 3588
		ClippingHierarchy = 8,
		// Token: 0x04000E05 RID: 3589
		Visuals = 16,
		// Token: 0x04000E06 RID: 3590
		VisualsHierarchy = 32,
		// Token: 0x04000E07 RID: 3591
		VisualsOpacityId = 64,
		// Token: 0x04000E08 RID: 3592
		Opacity = 128,
		// Token: 0x04000E09 RID: 3593
		OpacityHierarchy = 256,
		// Token: 0x04000E0A RID: 3594
		Color = 512,
		// Token: 0x04000E0B RID: 3595
		AllVisuals = 112
	}
}
