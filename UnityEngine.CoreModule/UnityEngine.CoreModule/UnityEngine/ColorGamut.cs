using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000B4 RID: 180
	[UsedByNativeCode]
	[NativeHeader("Runtime/Graphics/ColorGamut.h")]
	public enum ColorGamut
	{
		// Token: 0x0400020C RID: 524
		sRGB,
		// Token: 0x0400020D RID: 525
		Rec709,
		// Token: 0x0400020E RID: 526
		Rec2020,
		// Token: 0x0400020F RID: 527
		DisplayP3,
		// Token: 0x04000210 RID: 528
		HDR10,
		// Token: 0x04000211 RID: 529
		DolbyHDR,
		// Token: 0x04000212 RID: 530
		P3D65G22
	}
}
