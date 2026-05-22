using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000244 RID: 580
	[Flags]
	internal enum VersionChangeType
	{
		// Token: 0x0400074A RID: 1866
		Bindings = 1,
		// Token: 0x0400074B RID: 1867
		ViewData = 2,
		// Token: 0x0400074C RID: 1868
		Hierarchy = 4,
		// Token: 0x0400074D RID: 1869
		Layout = 8,
		// Token: 0x0400074E RID: 1870
		StyleSheet = 16,
		// Token: 0x0400074F RID: 1871
		Styles = 32,
		// Token: 0x04000750 RID: 1872
		Overflow = 64,
		// Token: 0x04000751 RID: 1873
		BorderRadius = 128,
		// Token: 0x04000752 RID: 1874
		BorderWidth = 256,
		// Token: 0x04000753 RID: 1875
		Transform = 512,
		// Token: 0x04000754 RID: 1876
		Size = 1024,
		// Token: 0x04000755 RID: 1877
		Repaint = 2048,
		// Token: 0x04000756 RID: 1878
		Opacity = 4096,
		// Token: 0x04000757 RID: 1879
		Color = 8192,
		// Token: 0x04000758 RID: 1880
		RenderHints = 16384,
		// Token: 0x04000759 RID: 1881
		TransitionProperty = 32768,
		// Token: 0x0400075A RID: 1882
		EventCallbackCategories = 65536,
		// Token: 0x0400075B RID: 1883
		Picking = 1048576
	}
}
