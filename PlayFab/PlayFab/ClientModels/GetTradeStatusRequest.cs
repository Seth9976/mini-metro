using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200033E RID: 830
	[Serializable]
	public class GetTradeStatusRequest : PlayFabRequestCommon
	{
		// Token: 0x04001162 RID: 4450
		public string OfferingPlayerId;

		// Token: 0x04001163 RID: 4451
		public string TradeId;
	}
}
