using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000F2 RID: 242
	[CallbackIdentity(1112)]
	[StructLayout(0, Pack = 8)]
	public struct GlobalStatsReceived_t
	{
		// Token: 0x040002E9 RID: 745
		public const int k_iCallback = 1112;

		// Token: 0x040002EA RID: 746
		public ulong m_nGameID;

		// Token: 0x040002EB RID: 747
		public EResult m_eResult;
	}
}
