using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001E4 RID: 484
	internal interface IPointerEventInternal
	{
		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000C1E RID: 3102
		// (set) Token: 0x06000C1F RID: 3103
		bool triggeredByOS { get; set; }

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000C20 RID: 3104
		// (set) Token: 0x06000C21 RID: 3105
		bool recomputeTopElementUnderPointer { get; set; }
	}
}
