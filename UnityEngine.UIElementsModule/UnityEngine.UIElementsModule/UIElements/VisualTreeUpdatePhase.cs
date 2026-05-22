using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000399 RID: 921
	internal enum VisualTreeUpdatePhase
	{
		// Token: 0x04000C7F RID: 3199
		ViewData,
		// Token: 0x04000C80 RID: 3200
		Bindings,
		// Token: 0x04000C81 RID: 3201
		Animation,
		// Token: 0x04000C82 RID: 3202
		Styles,
		// Token: 0x04000C83 RID: 3203
		Layout,
		// Token: 0x04000C84 RID: 3204
		TransformClip,
		// Token: 0x04000C85 RID: 3205
		Repaint,
		// Token: 0x04000C86 RID: 3206
		Count
	}
}
