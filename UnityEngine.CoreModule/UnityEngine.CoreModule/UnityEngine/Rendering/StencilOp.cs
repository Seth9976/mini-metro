using System;
using UnityEngine.Bindings;

namespace UnityEngine.Rendering
{
	// Token: 0x02000254 RID: 596
	[NativeHeader("Runtime/GfxDevice/GfxDeviceTypes.h")]
	public enum StencilOp
	{
		// Token: 0x04000649 RID: 1609
		Keep,
		// Token: 0x0400064A RID: 1610
		Zero,
		// Token: 0x0400064B RID: 1611
		Replace,
		// Token: 0x0400064C RID: 1612
		IncrementSaturate,
		// Token: 0x0400064D RID: 1613
		DecrementSaturate,
		// Token: 0x0400064E RID: 1614
		Invert,
		// Token: 0x0400064F RID: 1615
		IncrementWrap,
		// Token: 0x04000650 RID: 1616
		DecrementWrap
	}
}
