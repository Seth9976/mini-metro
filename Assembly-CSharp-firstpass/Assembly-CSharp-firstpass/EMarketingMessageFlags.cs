using System;

namespace Steamworks
{
	// Token: 0x0200014A RID: 330
	[Flags]
	public enum EMarketingMessageFlags
	{
		// Token: 0x040008CE RID: 2254
		k_EMarketingMessageFlagsNone = 0,
		// Token: 0x040008CF RID: 2255
		k_EMarketingMessageFlagsHighPriority = 1,
		// Token: 0x040008D0 RID: 2256
		k_EMarketingMessageFlagsPlatformWindows = 2,
		// Token: 0x040008D1 RID: 2257
		k_EMarketingMessageFlagsPlatformMac = 4,
		// Token: 0x040008D2 RID: 2258
		k_EMarketingMessageFlagsPlatformLinux = 8,
		// Token: 0x040008D3 RID: 2259
		k_EMarketingMessageFlagsPlatformRestrictions = 14
	}
}
