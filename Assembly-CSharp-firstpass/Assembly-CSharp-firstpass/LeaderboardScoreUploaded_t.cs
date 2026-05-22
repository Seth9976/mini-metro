using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000EC RID: 236
	[CallbackIdentity(1106)]
	[StructLayout(0, Pack = 8)]
	public struct LeaderboardScoreUploaded_t
	{
		// Token: 0x040002D2 RID: 722
		public const int k_iCallback = 1106;

		// Token: 0x040002D3 RID: 723
		public byte m_bSuccess;

		// Token: 0x040002D4 RID: 724
		public SteamLeaderboard_t m_hSteamLeaderboard;

		// Token: 0x040002D5 RID: 725
		public int m_nScore;

		// Token: 0x040002D6 RID: 726
		public byte m_bScoreChanged;

		// Token: 0x040002D7 RID: 727
		public int m_nGlobalRankNew;

		// Token: 0x040002D8 RID: 728
		public int m_nGlobalRankPrevious;
	}
}
