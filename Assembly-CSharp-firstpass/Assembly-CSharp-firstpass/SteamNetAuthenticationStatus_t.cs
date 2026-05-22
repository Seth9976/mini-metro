using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000A5 RID: 165
	[CallbackIdentity(1222)]
	[StructLayout(0, Pack = 8)]
	public struct SteamNetAuthenticationStatus_t
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600084F RID: 2127 RVA: 0x0000BFD7 File Offset: 0x0000A1D7
		// (set) Token: 0x06000850 RID: 2128 RVA: 0x0000BFE4 File Offset: 0x0000A1E4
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

		// Token: 0x040001AE RID: 430
		public const int k_iCallback = 1222;

		// Token: 0x040001AF RID: 431
		public ESteamNetworkingAvailability m_eAvail;

		// Token: 0x040001B0 RID: 432
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		private byte[] m_debugMsg_;
	}
}
