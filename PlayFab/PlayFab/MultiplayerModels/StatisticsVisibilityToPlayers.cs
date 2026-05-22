using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200012E RID: 302
	[Serializable]
	public class StatisticsVisibilityToPlayers : PlayFabBaseModel
	{
		// Token: 0x0400071A RID: 1818
		public bool ShowNumberOfPlayersMatching;

		// Token: 0x0400071B RID: 1819
		public bool ShowTimeToMatch;
	}
}
