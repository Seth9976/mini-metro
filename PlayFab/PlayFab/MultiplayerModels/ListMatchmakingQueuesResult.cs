using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000F3 RID: 243
	[Serializable]
	public class ListMatchmakingQueuesResult : PlayFabResultCommon
	{
		// Token: 0x04000644 RID: 1604
		public List<MatchmakingQueueConfig> MatchMakingQueues;
	}
}
