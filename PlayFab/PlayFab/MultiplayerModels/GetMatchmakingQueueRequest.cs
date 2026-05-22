using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000C1 RID: 193
	[Serializable]
	public class GetMatchmakingQueueRequest : PlayFabRequestCommon
	{
		// Token: 0x040005AD RID: 1453
		public Dictionary<string, string> CustomTags;

		// Token: 0x040005AE RID: 1454
		public string QueueName;
	}
}
