using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000311 RID: 785
	[Serializable]
	public class GetPlayerTradesRequest : PlayFabRequestCommon
	{
		// Token: 0x04001123 RID: 4387
		public TradeStatus? StatusFilter;
	}
}
