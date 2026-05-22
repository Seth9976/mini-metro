using System;

namespace UnityEngineInternal.Input
{
	// Token: 0x02000004 RID: 4
	[Flags]
	internal enum NativeInputUpdateType
	{
		// Token: 0x04000006 RID: 6
		Dynamic = 1,
		// Token: 0x04000007 RID: 7
		Fixed = 2,
		// Token: 0x04000008 RID: 8
		BeforeRender = 4,
		// Token: 0x04000009 RID: 9
		Editor = 8,
		// Token: 0x0400000A RID: 10
		IgnoreFocus = -2147483648
	}
}
