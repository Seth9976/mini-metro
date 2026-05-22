using System;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x020002A5 RID: 677
	[Flags]
	public enum TextureCreationFlags
	{
		// Token: 0x040007EA RID: 2026
		None = 0,
		// Token: 0x040007EB RID: 2027
		MipChain = 1,
		// Token: 0x040007EC RID: 2028
		DontInitializePixels = 4,
		// Token: 0x040007ED RID: 2029
		Crunch = 64,
		// Token: 0x040007EE RID: 2030
		DontUploadUponCreate = 1024,
		// Token: 0x040007EF RID: 2031
		IgnoreMipmapLimit = 2048
	}
}
