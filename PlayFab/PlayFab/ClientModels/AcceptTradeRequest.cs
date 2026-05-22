using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000298 RID: 664
	[Serializable]
	public class AcceptTradeRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E04 RID: 3588
		public List<string> AcceptedInventoryInstanceIds;

		// Token: 0x04000E05 RID: 3589
		public string OfferingPlayerId;

		// Token: 0x04000E06 RID: 3590
		public string TradeId;
	}
}
