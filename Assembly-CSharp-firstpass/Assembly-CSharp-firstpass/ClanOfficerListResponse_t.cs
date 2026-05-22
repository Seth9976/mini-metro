using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000039 RID: 57
	[CallbackIdentity(335)]
	[StructLayout(0, Pack = 8)]
	public struct ClanOfficerListResponse_t
	{
		// Token: 0x04000031 RID: 49
		public const int k_iCallback = 335;

		// Token: 0x04000032 RID: 50
		public CSteamID m_steamIDClan;

		// Token: 0x04000033 RID: 51
		public int m_cOfficers;

		// Token: 0x04000034 RID: 52
		public byte m_bSuccess;
	}
}
