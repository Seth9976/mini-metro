using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000094 RID: 148
	[Serializable]
	public class CreateServerBackfillTicketRequest : PlayFabRequestCommon
	{
		// Token: 0x04000511 RID: 1297
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000512 RID: 1298
		public int GiveUpAfterSeconds;

		// Token: 0x04000513 RID: 1299
		public List<MatchmakingPlayerWithTeamAssignment> Members;

		// Token: 0x04000514 RID: 1300
		public string QueueName;

		// Token: 0x04000515 RID: 1301
		public ServerDetails ServerDetails;
	}
}
