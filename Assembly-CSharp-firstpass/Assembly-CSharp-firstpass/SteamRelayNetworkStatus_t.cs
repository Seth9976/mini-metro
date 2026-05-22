using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000A6 RID: 166
	[CallbackIdentity(1281)]
	public struct SteamRelayNetworkStatus_t
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000851 RID: 2129 RVA: 0x0000BFF7 File Offset: 0x0000A1F7
		// (set) Token: 0x06000852 RID: 2130 RVA: 0x0000C004 File Offset: 0x0000A204
		public string m_debugMsg
		{
			get
			{
				return InteropHelp.ByteArrayToStringUTF8(this.m_debugMsg_);
			}
			set
			{
				InteropHelp.StringToByteArrayUTF8(value, this.m_debugMsg_, 256);
			}
		}

		// Token: 0x040001B1 RID: 433
		public const int k_iCallback = 1281;

		// Token: 0x040001B2 RID: 434
		public ESteamNetworkingAvailability m_eAvail;

		// Token: 0x040001B3 RID: 435
		public int m_bPingMeasurementInProgress;

		// Token: 0x040001B4 RID: 436
		public ESteamNetworkingAvailability m_eAvailNetworkConfig;

		// Token: 0x040001B5 RID: 437
		public ESteamNetworkingAvailability m_eAvailAnyRelay;

		// Token: 0x040001B6 RID: 438
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		private byte[] m_debugMsg_;
	}
}
