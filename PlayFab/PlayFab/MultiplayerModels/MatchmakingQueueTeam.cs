using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000109 RID: 265
	[Serializable]
	public class MatchmakingQueueTeam : PlayFabBaseModel
	{
		// Token: 0x04000694 RID: 1684
		public uint MaxTeamSize;

		// Token: 0x04000695 RID: 1685
		public uint MinTeamSize;

		// Token: 0x04000696 RID: 1686
		public string Name;
	}
}
