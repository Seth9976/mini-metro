using System;

namespace Steamworks
{
	// Token: 0x0200015C RID: 348
	public enum ESteamNetConnectionEnd
	{
		// Token: 0x040009BB RID: 2491
		k_ESteamNetConnectionEnd_Invalid,
		// Token: 0x040009BC RID: 2492
		k_ESteamNetConnectionEnd_App_Min = 1000,
		// Token: 0x040009BD RID: 2493
		k_ESteamNetConnectionEnd_App_Generic = 1000,
		// Token: 0x040009BE RID: 2494
		k_ESteamNetConnectionEnd_App_Max = 1999,
		// Token: 0x040009BF RID: 2495
		k_ESteamNetConnectionEnd_AppException_Min,
		// Token: 0x040009C0 RID: 2496
		k_ESteamNetConnectionEnd_AppException_Generic = 2000,
		// Token: 0x040009C1 RID: 2497
		k_ESteamNetConnectionEnd_AppException_Max = 2999,
		// Token: 0x040009C2 RID: 2498
		k_ESteamNetConnectionEnd_Local_Min,
		// Token: 0x040009C3 RID: 2499
		k_ESteamNetConnectionEnd_Local_OfflineMode,
		// Token: 0x040009C4 RID: 2500
		k_ESteamNetConnectionEnd_Local_ManyRelayConnectivity,
		// Token: 0x040009C5 RID: 2501
		k_ESteamNetConnectionEnd_Local_HostedServerPrimaryRelay,
		// Token: 0x040009C6 RID: 2502
		k_ESteamNetConnectionEnd_Local_NetworkConfig,
		// Token: 0x040009C7 RID: 2503
		k_ESteamNetConnectionEnd_Local_Rights,
		// Token: 0x040009C8 RID: 2504
		k_ESteamNetConnectionEnd_Local_P2P_ICE_NoPublicAddresses,
		// Token: 0x040009C9 RID: 2505
		k_ESteamNetConnectionEnd_Local_Max = 3999,
		// Token: 0x040009CA RID: 2506
		k_ESteamNetConnectionEnd_Remote_Min,
		// Token: 0x040009CB RID: 2507
		k_ESteamNetConnectionEnd_Remote_Timeout,
		// Token: 0x040009CC RID: 2508
		k_ESteamNetConnectionEnd_Remote_BadCrypt,
		// Token: 0x040009CD RID: 2509
		k_ESteamNetConnectionEnd_Remote_BadCert,
		// Token: 0x040009CE RID: 2510
		k_ESteamNetConnectionEnd_Remote_NotLoggedIn,
		// Token: 0x040009CF RID: 2511
		k_ESteamNetConnectionEnd_Remote_NotRunningApp,
		// Token: 0x040009D0 RID: 2512
		k_ESteamNetConnectionEnd_Remote_BadProtocolVersion,
		// Token: 0x040009D1 RID: 2513
		k_ESteamNetConnectionEnd_Remote_P2P_ICE_NoPublicAddresses,
		// Token: 0x040009D2 RID: 2514
		k_ESteamNetConnectionEnd_Remote_Max = 4999,
		// Token: 0x040009D3 RID: 2515
		k_ESteamNetConnectionEnd_Misc_Min,
		// Token: 0x040009D4 RID: 2516
		k_ESteamNetConnectionEnd_Misc_Generic,
		// Token: 0x040009D5 RID: 2517
		k_ESteamNetConnectionEnd_Misc_InternalError,
		// Token: 0x040009D6 RID: 2518
		k_ESteamNetConnectionEnd_Misc_Timeout,
		// Token: 0x040009D7 RID: 2519
		k_ESteamNetConnectionEnd_Misc_RelayConnectivity,
		// Token: 0x040009D8 RID: 2520
		k_ESteamNetConnectionEnd_Misc_SteamConnectivity,
		// Token: 0x040009D9 RID: 2521
		k_ESteamNetConnectionEnd_Misc_NoRelaySessionsToClient,
		// Token: 0x040009DA RID: 2522
		k_ESteamNetConnectionEnd_Misc_P2P_Rendezvous = 5008,
		// Token: 0x040009DB RID: 2523
		k_ESteamNetConnectionEnd_Misc_P2P_NAT_Firewall,
		// Token: 0x040009DC RID: 2524
		k_ESteamNetConnectionEnd_Misc_PeerSentNoConnection,
		// Token: 0x040009DD RID: 2525
		k_ESteamNetConnectionEnd_Misc_Max = 5999,
		// Token: 0x040009DE RID: 2526
		k_ESteamNetConnectionEnd__Force32Bit = 2147483647
	}
}
