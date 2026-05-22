using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020001B5 RID: 437
	[Serializable]
	[StructLayout(0, Pack = 8)]
	public struct SteamDatagramRelayAuthTicket
	{
		// Token: 0x06000A1C RID: 2588 RVA: 0x0000CE1B File Offset: 0x0000B01B
		public void Clear()
		{
		}

		// Token: 0x04000B34 RID: 2868
		private SteamNetworkingIdentity m_identityGameserver;

		// Token: 0x04000B35 RID: 2869
		private SteamNetworkingIdentity m_identityAuthorizedClient;

		// Token: 0x04000B36 RID: 2870
		private uint m_unPublicIP;

		// Token: 0x04000B37 RID: 2871
		private RTime32 m_rtimeTicketExpiry;

		// Token: 0x04000B38 RID: 2872
		private SteamDatagramHostedAddress m_routing;

		// Token: 0x04000B39 RID: 2873
		private uint m_nAppID;

		// Token: 0x04000B3A RID: 2874
		private int m_nRestrictToVirtualPort;

		// Token: 0x04000B3B RID: 2875
		private const int k_nMaxExtraFields = 16;

		// Token: 0x04000B3C RID: 2876
		private int m_nExtraFields;

		// Token: 0x04000B3D RID: 2877
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		private SteamDatagramRelayAuthTicket.ExtraField[] m_vecExtraFields;

		// Token: 0x020001B6 RID: 438
		[StructLayout(0, Pack = 8)]
		private struct ExtraField
		{
			// Token: 0x04000B3E RID: 2878
			private SteamDatagramRelayAuthTicket.ExtraField.EType m_eType;

			// Token: 0x04000B3F RID: 2879
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 28)]
			private byte[] m_szName;

			// Token: 0x04000B40 RID: 2880
			private SteamDatagramRelayAuthTicket.ExtraField.OptionValue m_val;

			// Token: 0x020001B7 RID: 439
			private enum EType
			{
				// Token: 0x04000B42 RID: 2882
				k_EType_String,
				// Token: 0x04000B43 RID: 2883
				k_EType_Int,
				// Token: 0x04000B44 RID: 2884
				k_EType_Fixed64
			}

			// Token: 0x020001B8 RID: 440
			[StructLayout(2)]
			private struct OptionValue
			{
				// Token: 0x04000B45 RID: 2885
				[FieldOffset(0)]
				[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
				private byte[] m_szStringValue;

				// Token: 0x04000B46 RID: 2886
				[FieldOffset(0)]
				private long m_nIntValue;

				// Token: 0x04000B47 RID: 2887
				[FieldOffset(0)]
				private ulong m_nFixed64Value;
			}
		}
	}
}
