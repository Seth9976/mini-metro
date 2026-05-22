using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000A0 RID: 160
	[CallbackIdentity(1203)]
	[StructLayout(0, Pack = 1)]
	public struct P2PSessionConnectFail_t
	{
		// Token: 0x0400019E RID: 414
		public const int k_iCallback = 1203;

		// Token: 0x0400019F RID: 415
		public CSteamID m_steamIDRemote;

		// Token: 0x040001A0 RID: 416
		public byte m_eP2PSessionError;
	}
}
