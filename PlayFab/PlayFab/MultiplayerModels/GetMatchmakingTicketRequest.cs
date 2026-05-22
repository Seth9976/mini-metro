using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000C3 RID: 195
	[Serializable]
	public class GetMatchmakingTicketRequest : PlayFabRequestCommon
	{
		// Token: 0x040005B0 RID: 1456
		public Dictionary<string, string> CustomTags;

		// Token: 0x040005B1 RID: 1457
		public bool EscapeObject;

		// Token: 0x040005B2 RID: 1458
		public string QueueName;

		// Token: 0x040005B3 RID: 1459
		public string TicketId;
	}
}
