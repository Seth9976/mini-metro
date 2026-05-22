using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002F8 RID: 760
	[Serializable]
	public class GetLeaderboardAroundCharacterResult : PlayFabResultCommon
	{
		// Token: 0x040010D7 RID: 4311
		public List<CharacterLeaderboardEntry> Leaderboard;
	}
}
