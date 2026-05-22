using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002EC RID: 748
	[Serializable]
	public class GetCharacterLeaderboardRequest : PlayFabRequestCommon
	{
		// Token: 0x040010AC RID: 4268
		public int? MaxResultsCount;

		// Token: 0x040010AD RID: 4269
		public int StartPosition;

		// Token: 0x040010AE RID: 4270
		public string StatisticName;
	}
}
