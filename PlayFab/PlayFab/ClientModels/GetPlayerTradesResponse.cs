using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000312 RID: 786
	[Serializable]
	public class GetPlayerTradesResponse : PlayFabResultCommon
	{
		// Token: 0x04001124 RID: 4388
		public List<TradeInfo> AcceptedTrades;

		// Token: 0x04001125 RID: 4389
		public List<TradeInfo> OpenedTrades;
	}
}
