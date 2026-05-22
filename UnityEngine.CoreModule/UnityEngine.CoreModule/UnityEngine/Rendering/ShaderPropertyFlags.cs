using System;

namespace UnityEngine.Rendering
{
	// Token: 0x0200027A RID: 634
	[Flags]
	public enum ShaderPropertyFlags
	{
		// Token: 0x04000742 RID: 1858
		None = 0,
		// Token: 0x04000743 RID: 1859
		HideInInspector = 1,
		// Token: 0x04000744 RID: 1860
		PerRendererData = 2,
		// Token: 0x04000745 RID: 1861
		NoScaleOffset = 4,
		// Token: 0x04000746 RID: 1862
		Normal = 8,
		// Token: 0x04000747 RID: 1863
		HDR = 16,
		// Token: 0x04000748 RID: 1864
		Gamma = 32,
		// Token: 0x04000749 RID: 1865
		NonModifiableTextureData = 64,
		// Token: 0x0400074A RID: 1866
		MainTexture = 128,
		// Token: 0x0400074B RID: 1867
		MainColor = 256
	}
}
