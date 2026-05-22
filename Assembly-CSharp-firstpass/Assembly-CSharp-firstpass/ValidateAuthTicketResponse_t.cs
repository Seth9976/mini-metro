using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000DF RID: 223
	[CallbackIdentity(143)]
	[StructLayout(0, Pack = 4)]
	public struct ValidateAuthTicketResponse_t
	{
		// Token: 0x0400029E RID: 670
		public const int k_iCallback = 143;

		// Token: 0x0400029F RID: 671
		public CSteamID m_SteamID;

		// Token: 0x040002A0 RID: 672
		public EAuthSessionResponse m_eAuthSessionResponse;

		// Token: 0x040002A1 RID: 673
		public CSteamID m_OwnerSteamID;
	}
}
