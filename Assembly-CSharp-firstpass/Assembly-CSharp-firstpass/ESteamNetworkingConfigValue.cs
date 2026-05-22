using System;

namespace Steamworks
{
	// Token: 0x0200015F RID: 351
	public enum ESteamNetworkingConfigValue
	{
		// Token: 0x040009ED RID: 2541
		k_ESteamNetworkingConfig_Invalid,
		// Token: 0x040009EE RID: 2542
		k_ESteamNetworkingConfig_FakePacketLoss_Send = 2,
		// Token: 0x040009EF RID: 2543
		k_ESteamNetworkingConfig_FakePacketLoss_Recv,
		// Token: 0x040009F0 RID: 2544
		k_ESteamNetworkingConfig_FakePacketLag_Send,
		// Token: 0x040009F1 RID: 2545
		k_ESteamNetworkingConfig_FakePacketLag_Recv,
		// Token: 0x040009F2 RID: 2546
		k_ESteamNetworkingConfig_FakePacketReorder_Send,
		// Token: 0x040009F3 RID: 2547
		k_ESteamNetworkingConfig_FakePacketReorder_Recv,
		// Token: 0x040009F4 RID: 2548
		k_ESteamNetworkingConfig_FakePacketReorder_Time,
		// Token: 0x040009F5 RID: 2549
		k_ESteamNetworkingConfig_FakePacketDup_Send = 26,
		// Token: 0x040009F6 RID: 2550
		k_ESteamNetworkingConfig_FakePacketDup_Recv,
		// Token: 0x040009F7 RID: 2551
		k_ESteamNetworkingConfig_FakePacketDup_TimeMax,
		// Token: 0x040009F8 RID: 2552
		k_ESteamNetworkingConfig_TimeoutInitial = 24,
		// Token: 0x040009F9 RID: 2553
		k_ESteamNetworkingConfig_TimeoutConnected,
		// Token: 0x040009FA RID: 2554
		k_ESteamNetworkingConfig_SendBufferSize = 9,
		// Token: 0x040009FB RID: 2555
		k_ESteamNetworkingConfig_SendRateMin,
		// Token: 0x040009FC RID: 2556
		k_ESteamNetworkingConfig_SendRateMax,
		// Token: 0x040009FD RID: 2557
		k_ESteamNetworkingConfig_NagleTime,
		// Token: 0x040009FE RID: 2558
		k_ESteamNetworkingConfig_IP_AllowWithoutAuth = 23,
		// Token: 0x040009FF RID: 2559
		k_ESteamNetworkingConfig_MTU_PacketSize = 32,
		// Token: 0x04000A00 RID: 2560
		k_ESteamNetworkingConfig_MTU_DataSize,
		// Token: 0x04000A01 RID: 2561
		k_ESteamNetworkingConfig_Unencrypted,
		// Token: 0x04000A02 RID: 2562
		k_ESteamNetworkingConfig_EnumerateDevVars,
		// Token: 0x04000A03 RID: 2563
		k_ESteamNetworkingConfig_SymmetricConnect = 37,
		// Token: 0x04000A04 RID: 2564
		k_ESteamNetworkingConfig_LocalVirtualPort,
		// Token: 0x04000A05 RID: 2565
		k_ESteamNetworkingConfig_Callback_ConnectionStatusChanged = 201,
		// Token: 0x04000A06 RID: 2566
		k_ESteamNetworkingConfig_Callback_AuthStatusChanged,
		// Token: 0x04000A07 RID: 2567
		k_ESteamNetworkingConfig_Callback_RelayNetworkStatusChanged,
		// Token: 0x04000A08 RID: 2568
		k_ESteamNetworkingConfig_Callback_MessagesSessionRequest,
		// Token: 0x04000A09 RID: 2569
		k_ESteamNetworkingConfig_Callback_MessagesSessionFailed,
		// Token: 0x04000A0A RID: 2570
		k_ESteamNetworkingConfig_P2P_STUN_ServerList = 103,
		// Token: 0x04000A0B RID: 2571
		k_ESteamNetworkingConfig_P2P_Transport_ICE_Enable,
		// Token: 0x04000A0C RID: 2572
		k_ESteamNetworkingConfig_P2P_Transport_ICE_Penalty,
		// Token: 0x04000A0D RID: 2573
		k_ESteamNetworkingConfig_P2P_Transport_SDR_Penalty,
		// Token: 0x04000A0E RID: 2574
		k_ESteamNetworkingConfig_SDRClient_ConsecutitivePingTimeoutsFailInitial = 19,
		// Token: 0x04000A0F RID: 2575
		k_ESteamNetworkingConfig_SDRClient_ConsecutitivePingTimeoutsFail,
		// Token: 0x04000A10 RID: 2576
		k_ESteamNetworkingConfig_SDRClient_MinPingsBeforePingAccurate,
		// Token: 0x04000A11 RID: 2577
		k_ESteamNetworkingConfig_SDRClient_SingleSocket,
		// Token: 0x04000A12 RID: 2578
		k_ESteamNetworkingConfig_SDRClient_ForceRelayCluster = 29,
		// Token: 0x04000A13 RID: 2579
		k_ESteamNetworkingConfig_SDRClient_DebugTicketAddress,
		// Token: 0x04000A14 RID: 2580
		k_ESteamNetworkingConfig_SDRClient_ForceProxyAddr,
		// Token: 0x04000A15 RID: 2581
		k_ESteamNetworkingConfig_SDRClient_FakeClusterPing = 36,
		// Token: 0x04000A16 RID: 2582
		k_ESteamNetworkingConfig_LogLevel_AckRTT = 13,
		// Token: 0x04000A17 RID: 2583
		k_ESteamNetworkingConfig_LogLevel_PacketDecode,
		// Token: 0x04000A18 RID: 2584
		k_ESteamNetworkingConfig_LogLevel_Message,
		// Token: 0x04000A19 RID: 2585
		k_ESteamNetworkingConfig_LogLevel_PacketGaps,
		// Token: 0x04000A1A RID: 2586
		k_ESteamNetworkingConfig_LogLevel_P2PRendezvous,
		// Token: 0x04000A1B RID: 2587
		k_ESteamNetworkingConfig_LogLevel_SDRRelayPings,
		// Token: 0x04000A1C RID: 2588
		k_ESteamNetworkingConfigValue__Force32Bit = 2147483647
	}
}
