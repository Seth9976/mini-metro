using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000CC RID: 204
	[Serializable]
	public class GetQueueStatisticsRequest : PlayFabRequestCommon
	{
		// Token: 0x040005DB RID: 1499
		public Dictionary<string, string> CustomTags;

		// Token: 0x040005DC RID: 1500
		public string QueueName;
	}
}
