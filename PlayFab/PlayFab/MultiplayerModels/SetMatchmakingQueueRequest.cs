using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200012A RID: 298
	[Serializable]
	public class SetMatchmakingQueueRequest : PlayFabRequestCommon
	{
		// Token: 0x04000712 RID: 1810
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000713 RID: 1811
		public MatchmakingQueueConfig MatchmakingQueue;
	}
}
