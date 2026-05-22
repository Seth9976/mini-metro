using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002F7 RID: 759
	[Serializable]
	public class GetLeaderboardAroundCharacterRequest : PlayFabRequestCommon
	{
		// Token: 0x040010D4 RID: 4308
		public string CharacterId;

		// Token: 0x040010D5 RID: 4309
		public int? MaxResultsCount;

		// Token: 0x040010D6 RID: 4310
		public string StatisticName;
	}
}
