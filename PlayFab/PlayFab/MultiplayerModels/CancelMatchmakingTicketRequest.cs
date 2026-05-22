using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200007C RID: 124
	[Serializable]
	public class CancelMatchmakingTicketRequest : PlayFabRequestCommon
	{
		// Token: 0x0400046A RID: 1130
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400046B RID: 1131
		public string QueueName;

		// Token: 0x0400046C RID: 1132
		public string TicketId;
	}
}
