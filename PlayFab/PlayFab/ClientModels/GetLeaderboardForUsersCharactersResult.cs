using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002FC RID: 764
	[Serializable]
	public class GetLeaderboardForUsersCharactersResult : PlayFabResultCommon
	{
		// Token: 0x040010E2 RID: 4322
		public List<CharacterLeaderboardEntry> Leaderboard;
	}
}
