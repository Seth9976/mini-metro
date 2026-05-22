using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000096 RID: 150
	[Serializable]
	public class CreateServerMatchmakingTicketRequest : PlayFabRequestCommon
	{
		// Token: 0x04000517 RID: 1303
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000518 RID: 1304
		public int GiveUpAfterSeconds;

		// Token: 0x04000519 RID: 1305
		public List<MatchmakingPlayer> Members;

		// Token: 0x0400051A RID: 1306
		public string QueueName;
	}
}
