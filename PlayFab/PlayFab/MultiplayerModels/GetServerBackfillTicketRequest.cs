using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000D0 RID: 208
	[Serializable]
	public class GetServerBackfillTicketRequest : PlayFabRequestCommon
	{
		// Token: 0x040005E5 RID: 1509
		public Dictionary<string, string> CustomTags;

		// Token: 0x040005E6 RID: 1510
		public bool EscapeObject;

		// Token: 0x040005E7 RID: 1511
		public string QueueName;

		// Token: 0x040005E8 RID: 1512
		public string TicketId;
	}
}
