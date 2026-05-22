using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200016D RID: 365
	[StructLayout(0, Pack = 8)]
	public struct LeaderboardEntry_t
	{
		// Token: 0x04000A78 RID: 2680
		public CSteamID m_steamIDUser;

		// Token: 0x04000A79 RID: 2681
		public int m_nGlobalRank;

		// Token: 0x04000A7A RID: 2682
		public int m_nScore;

		// Token: 0x04000A7B RID: 2683
		public int m_cDetails;

		// Token: 0x04000A7C RID: 2684
		public UGCHandle_t m_hUGC;
	}
}
