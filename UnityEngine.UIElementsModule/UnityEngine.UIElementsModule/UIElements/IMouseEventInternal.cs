using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001B0 RID: 432
	internal interface IMouseEventInternal
	{
		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000B17 RID: 2839
		// (set) Token: 0x06000B18 RID: 2840
		bool triggeredByOS { get; set; }

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000B19 RID: 2841
		// (set) Token: 0x06000B1A RID: 2842
		bool recomputeTopElementUnderMouse { get; set; }

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000B1B RID: 2843
		// (set) Token: 0x06000B1C RID: 2844
		IPointerEvent sourcePointerEvent { get; set; }
	}
}
