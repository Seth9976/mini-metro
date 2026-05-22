using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000FC RID: 252
	[Serializable]
	public class ListServerBackfillTicketsForPlayerRequest : PlayFabRequestCommon
	{
		// Token: 0x0400065A RID: 1626
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400065B RID: 1627
		public EntityKey Entity;

		// Token: 0x0400065C RID: 1628
		public string QueueName;
	}
}
