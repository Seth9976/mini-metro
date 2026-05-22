using System;

namespace UnityEngine
{
	// Token: 0x020000BD RID: 189
	[Flags]
	public enum RenderTextureCreationFlags
	{
		// Token: 0x04000299 RID: 665
		MipMap = 1,
		// Token: 0x0400029A RID: 666
		AutoGenerateMips = 2,
		// Token: 0x0400029B RID: 667
		SRGB = 4,
		// Token: 0x0400029C RID: 668
		EyeTexture = 8,
		// Token: 0x0400029D RID: 669
		EnableRandomWrite = 16,
		// Token: 0x0400029E RID: 670
		CreatedFromScript = 32,
		// Token: 0x0400029F RID: 671
		AllowVerticalFlip = 128,
		// Token: 0x040002A0 RID: 672
		NoResolvedColorSurface = 256,
		// Token: 0x040002A1 RID: 673
		DynamicallyScalable = 1024,
		// Token: 0x040002A2 RID: 674
		BindMS = 2048
	}
}
