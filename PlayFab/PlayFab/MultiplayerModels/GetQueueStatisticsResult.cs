using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000CD RID: 205
	[Serializable]
	public class GetQueueStatisticsResult : PlayFabResultCommon
	{
		// Token: 0x040005DD RID: 1501
		public uint? NumberOfPlayersMatching;

		// Token: 0x040005DE RID: 1502
		public Statistics TimeToMatchStatisticsInSeconds;
	}
}
