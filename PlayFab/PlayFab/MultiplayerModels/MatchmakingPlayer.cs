using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000105 RID: 261
	[Serializable]
	public class MatchmakingPlayer : PlayFabBaseModel
	{
		// Token: 0x0400067C RID: 1660
		public MatchmakingPlayerAttributes Attributes;

		// Token: 0x0400067D RID: 1661
		public EntityKey Entity;
	}
}
