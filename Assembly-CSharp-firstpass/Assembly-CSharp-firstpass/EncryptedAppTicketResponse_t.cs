using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000E1 RID: 225
	[CallbackIdentity(154)]
	[StructLayout(0, Pack = 8)]
	public struct EncryptedAppTicketResponse_t
	{
		// Token: 0x040002A6 RID: 678
		public const int k_iCallback = 154;

		// Token: 0x040002A7 RID: 679
		public EResult m_eResult;
	}
}
