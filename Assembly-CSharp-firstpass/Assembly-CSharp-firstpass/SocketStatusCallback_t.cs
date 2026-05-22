using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000A1 RID: 161
	[CallbackIdentity(1201)]
	[StructLayout(0, Pack = 4)]
	public struct SocketStatusCallback_t
	{
		// Token: 0x040001A1 RID: 417
		public const int k_iCallback = 1201;

		// Token: 0x040001A2 RID: 418
		public SNetSocket_t m_hSocket;

		// Token: 0x040001A3 RID: 419
		public SNetListenSocket_t m_hListenSocket;

		// Token: 0x040001A4 RID: 420
		public CSteamID m_steamIDRemote;

		// Token: 0x040001A5 RID: 421
		public int m_eSNetSocketState;
	}
}
