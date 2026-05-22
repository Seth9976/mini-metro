using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000D1 RID: 209
	[Serializable]
	public class GetServerBackfillTicketResult : PlayFabResultCommon
	{
		// Token: 0x040005E9 RID: 1513
		public string CancellationReasonString;

		// Token: 0x040005EA RID: 1514
		public DateTime Created;

		// Token: 0x040005EB RID: 1515
		public int GiveUpAfterSeconds;

		// Token: 0x040005EC RID: 1516
		public string MatchId;

		// Token: 0x040005ED RID: 1517
		public List<MatchmakingPlayerWithTeamAssignment> Members;

		// Token: 0x040005EE RID: 1518
		public string QueueName;

		// Token: 0x040005EF RID: 1519
		public ServerDetails ServerDetails;

		// Token: 0x040005F0 RID: 1520
		public string Status;

		// Token: 0x040005F1 RID: 1521
		public string TicketId;
	}
}
