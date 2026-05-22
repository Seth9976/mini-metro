using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200011D RID: 285
	[Serializable]
	public class RemoveMatchmakingQueueRequest : PlayFabRequestCommon
	{
		// Token: 0x040006DC RID: 1756
		public Dictionary<string, string> CustomTags;

		// Token: 0x040006DD RID: 1757
		public string QueueName;
	}
}
