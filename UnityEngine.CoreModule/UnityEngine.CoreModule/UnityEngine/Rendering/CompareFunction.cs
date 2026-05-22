using System;
using UnityEngine.Bindings;

namespace UnityEngine.Rendering
{
	// Token: 0x02000252 RID: 594
	[NativeHeader("Runtime/GfxDevice/GfxDeviceTypes.h")]
	public enum CompareFunction
	{
		// Token: 0x04000639 RID: 1593
		Disabled,
		// Token: 0x0400063A RID: 1594
		Never,
		// Token: 0x0400063B RID: 1595
		Less,
		// Token: 0x0400063C RID: 1596
		Equal,
		// Token: 0x0400063D RID: 1597
		LessEqual,
		// Token: 0x0400063E RID: 1598
		Greater,
		// Token: 0x0400063F RID: 1599
		NotEqual,
		// Token: 0x04000640 RID: 1600
		GreaterEqual,
		// Token: 0x04000641 RID: 1601
		Always
	}
}
