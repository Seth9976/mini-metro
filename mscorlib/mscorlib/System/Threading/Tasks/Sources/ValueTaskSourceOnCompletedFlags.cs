using System;

namespace System.Threading.Tasks.Sources
{
	// Token: 0x020002C4 RID: 708
	[Flags]
	public enum ValueTaskSourceOnCompletedFlags
	{
		// Token: 0x04000C70 RID: 3184
		None = 0,
		// Token: 0x04000C71 RID: 3185
		UseSchedulingContext = 1,
		// Token: 0x04000C72 RID: 3186
		FlowExecutionContext = 2
	}
}
