using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000DD RID: 221
	[Serializable]
	public class JoinMatchmakingTicketRequest : PlayFabRequestCommon
	{
		// Token: 0x0400060C RID: 1548
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400060D RID: 1549
		public MatchmakingPlayer Member;

		// Token: 0x0400060E RID: 1550
		public string QueueName;

		// Token: 0x0400060F RID: 1551
		public string TicketId;
	}
}
