using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000089 RID: 137
	[CallbackIdentity(5301)]
	[StructLayout(0, Pack = 8)]
	public struct JoinPartyCallback_t
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600084D RID: 2125 RVA: 0x0000BFB7 File Offset: 0x0000A1B7
		// (set) Token: 0x0600084E RID: 2126 RVA: 0x0000BFC4 File Offset: 0x0000A1C4
		public string m_rgchConnectString
		{
			get
			{
				return InteropHelp.ByteArrayToStringUTF8(this.m_rgchConnectString_);
			}
			set
			{
				InteropHelp.StringToByteArrayUTF8(value, this.m_rgchConnectString_, 256);
			}
		}

		// Token: 0x04000176 RID: 374
		public const int k_iCallback = 5301;

		// Token: 0x04000177 RID: 375
		public EResult m_eResult;

		// Token: 0x04000178 RID: 376
		public PartyBeaconID_t m_ulBeaconID;

		// Token: 0x04000179 RID: 377
		public CSteamID m_SteamIDBeaconOwner;

		// Token: 0x0400017A RID: 378
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		private byte[] m_rgchConnectString_;
	}
}
