using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000C2 RID: 194
	[Serializable]
	public class GetMatchmakingQueueResult : PlayFabResultCommon
	{
		// Token: 0x040005AF RID: 1455
		public MatchmakingQueueConfig MatchmakingQueue;
	}
}
