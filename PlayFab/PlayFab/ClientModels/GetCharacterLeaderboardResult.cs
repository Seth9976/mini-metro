using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002ED RID: 749
	[Serializable]
	public class GetCharacterLeaderboardResult : PlayFabResultCommon
	{
		// Token: 0x040010AF RID: 4271
		public List<CharacterLeaderboardEntry> Leaderboard;
	}
}
