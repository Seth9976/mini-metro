using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200009F RID: 159
	[CallbackIdentity(1202)]
	[StructLayout(0, Pack = 8)]
	public struct P2PSessionRequest_t
	{
		// Token: 0x0400019C RID: 412
		public const int k_iCallback = 1202;

		// Token: 0x0400019D RID: 413
		public CSteamID m_steamIDRemote;
	}
}
