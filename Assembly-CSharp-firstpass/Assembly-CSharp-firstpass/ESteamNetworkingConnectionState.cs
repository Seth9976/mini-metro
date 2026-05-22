using System;

namespace Steamworks
{
	// Token: 0x0200015B RID: 347
	public enum ESteamNetworkingConnectionState
	{
		// Token: 0x040009B0 RID: 2480
		k_ESteamNetworkingConnectionState_None,
		// Token: 0x040009B1 RID: 2481
		k_ESteamNetworkingConnectionState_Connecting,
		// Token: 0x040009B2 RID: 2482
		k_ESteamNetworkingConnectionState_FindingRoute,
		// Token: 0x040009B3 RID: 2483
		k_ESteamNetworkingConnectionState_Connected,
		// Token: 0x040009B4 RID: 2484
		k_ESteamNetworkingConnectionState_ClosedByPeer,
		// Token: 0x040009B5 RID: 2485
		k_ESteamNetworkingConnectionState_ProblemDetectedLocally,
		// Token: 0x040009B6 RID: 2486
		k_ESteamNetworkingConnectionState_FinWait = -1,
		// Token: 0x040009B7 RID: 2487
		k_ESteamNetworkingConnectionState_Linger = -2,
		// Token: 0x040009B8 RID: 2488
		k_ESteamNetworkingConnectionState_Dead = -3,
		// Token: 0x040009B9 RID: 2489
		k_ESteamNetworkingConnectionState__Force32Bit = 2147483647
	}
}
