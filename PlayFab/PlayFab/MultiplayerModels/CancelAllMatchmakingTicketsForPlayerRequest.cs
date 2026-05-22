using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000077 RID: 119
	[Serializable]
	public class CancelAllMatchmakingTicketsForPlayerRequest : PlayFabRequestCommon
	{
		// Token: 0x04000460 RID: 1120
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000461 RID: 1121
		public EntityKey Entity;

		// Token: 0x04000462 RID: 1122
		public string QueueName;
	}
}
