using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000E2 RID: 226
	[CallbackIdentity(163)]
	[StructLayout(0, Pack = 8)]
	public struct GetAuthSessionTicketResponse_t
	{
		// Token: 0x040002A8 RID: 680
		public const int k_iCallback = 163;

		// Token: 0x040002A9 RID: 681
		public HAuthTicket m_hAuthTicket;

		// Token: 0x040002AA RID: 682
		public EResult m_eResult;
	}
}
