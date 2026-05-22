using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000F4 RID: 244
	[Serializable]
	public class ListMatchmakingTicketsForPlayerRequest : PlayFabRequestCommon
	{
		// Token: 0x04000645 RID: 1605
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000646 RID: 1606
		public EntityKey Entity;

		// Token: 0x04000647 RID: 1607
		public string QueueName;
	}
}
