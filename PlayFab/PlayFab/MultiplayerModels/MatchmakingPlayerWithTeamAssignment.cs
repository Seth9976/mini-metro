using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000107 RID: 263
	[Serializable]
	public class MatchmakingPlayerWithTeamAssignment : PlayFabBaseModel
	{
		// Token: 0x04000680 RID: 1664
		public MatchmakingPlayerAttributes Attributes;

		// Token: 0x04000681 RID: 1665
		public EntityKey Entity;

		// Token: 0x04000682 RID: 1666
		public string TeamId;
	}
}
