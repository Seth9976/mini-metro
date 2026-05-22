using System;

namespace Steamworks
{
	// Token: 0x02000114 RID: 276
	[Flags]
	public enum EChatMemberStateChange
	{
		// Token: 0x040006A7 RID: 1703
		k_EChatMemberStateChangeEntered = 1,
		// Token: 0x040006A8 RID: 1704
		k_EChatMemberStateChangeLeft = 2,
		// Token: 0x040006A9 RID: 1705
		k_EChatMemberStateChangeDisconnected = 4,
		// Token: 0x040006AA RID: 1706
		k_EChatMemberStateChangeKicked = 8,
		// Token: 0x040006AB RID: 1707
		k_EChatMemberStateChangeBanned = 16
	}
}
