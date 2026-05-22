using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200007E RID: 126
	[Serializable]
	public class CancelServerBackfillTicketRequest : PlayFabRequestCommon
	{
		// Token: 0x0400046D RID: 1133
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400046E RID: 1134
		public string QueueName;

		// Token: 0x0400046F RID: 1135
		public string TicketId;
	}
}
