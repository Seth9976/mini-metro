using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000C4 RID: 196
	[Serializable]
	public class GetMatchmakingTicketResult : PlayFabResultCommon
	{
		// Token: 0x040005B4 RID: 1460
		public string CancellationReasonString;

		// Token: 0x040005B5 RID: 1461
		public uint? ChangeNumber;

		// Token: 0x040005B6 RID: 1462
		public DateTime Created;

		// Token: 0x040005B7 RID: 1463
		public EntityKey Creator;

		// Token: 0x040005B8 RID: 1464
		public int GiveUpAfterSeconds;

		// Token: 0x040005B9 RID: 1465
		public string MatchId;

		// Token: 0x040005BA RID: 1466
		public List<MatchmakingPlayer> Members;

		// Token: 0x040005BB RID: 1467
		public List<EntityKey> MembersToMatchWith;

		// Token: 0x040005BC RID: 1468
		public string QueueName;

		// Token: 0x040005BD RID: 1469
		public string Status;

		// Token: 0x040005BE RID: 1470
		public string TicketId;
	}
}
