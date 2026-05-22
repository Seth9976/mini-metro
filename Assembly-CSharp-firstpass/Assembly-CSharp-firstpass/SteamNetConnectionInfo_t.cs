using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000171 RID: 369
	[StructLayout(0, Pack = 8)]
	public struct SteamNetConnectionInfo_t
	{
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600087A RID: 2170 RVA: 0x0000C287 File Offset: 0x0000A487
		// (set) Token: 0x0600087B RID: 2171 RVA: 0x0000C294 File Offset: 0x0000A494
		public string m_szEndDebug
		{
			get
			{
				return InteropHelp.ByteArrayToStringUTF8(this.m_szEndDebug_);
			}
			set
			{
				InteropHelp.StringToByteArrayUTF8(value, this.m_szEndDebug_, 128);
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600087C RID: 2172 RVA: 0x0000C2A7 File Offset: 0x0000A4A7
		// (set) Token: 0x0600087D RID: 2173 RVA: 0x0000C2B4 File Offset: 0x0000A4B4
		public string m_szConnectionDescription
		{
			get
			{
				return InteropHelp.ByteArrayToStringUTF8(this.m_szConnectionDescription_);
			}
			set
			{
				InteropHelp.StringToByteArrayUTF8(value, this.m_szConnectionDescription_, 128);
			}
		}

		// Token: 0x04000A89 RID: 2697
		public SteamNetworkingIdentity m_identityRemote;

		// Token: 0x04000A8A RID: 2698
		public long m_nUserData;

		// Token: 0x04000A8B RID: 2699
		public HSteamListenSocket m_hListenSocket;

		// Token: 0x04000A8C RID: 2700
		public SteamNetworkingIPAddr m_addrRemote;

		// Token: 0x04000A8D RID: 2701
		public ushort m__pad1;

		// Token: 0x04000A8E RID: 2702
		public SteamNetworkingPOPID m_idPOPRemote;

		// Token: 0x04000A8F RID: 2703
		public SteamNetworkingPOPID m_idPOPRelay;

		// Token: 0x04000A90 RID: 2704
		public ESteamNetworkingConnectionState m_eState;

		// Token: 0x04000A91 RID: 2705
		public int m_eEndReason;

		// Token: 0x04000A92 RID: 2706
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		private byte[] m_szEndDebug_;

		// Token: 0x04000A93 RID: 2707
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		private byte[] m_szConnectionDescription_;

		// Token: 0x04000A94 RID: 2708
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public uint[] reserved;
	}
}
