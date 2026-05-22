using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000079 RID: 121
	[Serializable]
	public class CancelAllServerBackfillTicketsForPlayerRequest : PlayFabRequestCommon
	{
		// Token: 0x04000463 RID: 1123
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000464 RID: 1124
		public EntityKey Entity;

		// Token: 0x04000465 RID: 1125
		public string QueueName;
	}
}
