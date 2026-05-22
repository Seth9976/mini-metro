using System;

namespace System.Threading
{
	// Token: 0x02000250 RID: 592
	[Serializable]
	internal enum StackCrawlMark
	{
		// Token: 0x04000AFC RID: 2812
		LookForMe,
		// Token: 0x04000AFD RID: 2813
		LookForMyCaller,
		// Token: 0x04000AFE RID: 2814
		LookForMyCallersCaller,
		// Token: 0x04000AFF RID: 2815
		LookForThread
	}
}
