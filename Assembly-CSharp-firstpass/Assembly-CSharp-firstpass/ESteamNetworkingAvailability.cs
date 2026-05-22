using System;

namespace Steamworks
{
	// Token: 0x02000159 RID: 345
	public enum ESteamNetworkingAvailability
	{
		// Token: 0x0400099D RID: 2461
		k_ESteamNetworkingAvailability_CannotTry = -102,
		// Token: 0x0400099E RID: 2462
		k_ESteamNetworkingAvailability_Failed,
		// Token: 0x0400099F RID: 2463
		k_ESteamNetworkingAvailability_Previously,
		// Token: 0x040009A0 RID: 2464
		k_ESteamNetworkingAvailability_Retrying = -10,
		// Token: 0x040009A1 RID: 2465
		k_ESteamNetworkingAvailability_NeverTried = 1,
		// Token: 0x040009A2 RID: 2466
		k_ESteamNetworkingAvailability_Waiting,
		// Token: 0x040009A3 RID: 2467
		k_ESteamNetworkingAvailability_Attempting,
		// Token: 0x040009A4 RID: 2468
		k_ESteamNetworkingAvailability_Current = 100,
		// Token: 0x040009A5 RID: 2469
		k_ESteamNetworkingAvailability_Unknown = 0,
		// Token: 0x040009A6 RID: 2470
		k_ESteamNetworkingAvailability__Force32bit = 2147483647
	}
}
