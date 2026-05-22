using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200038D RID: 909
	[Serializable]
	public class OpenTradeRequest : PlayFabRequestCommon
	{
		// Token: 0x040012B1 RID: 4785
		public List<string> AllowedPlayerIds;

		// Token: 0x040012B2 RID: 4786
		public List<string> OfferedInventoryInstanceIds;

		// Token: 0x040012B3 RID: 4787
		public List<string> RequestedCatalogItemIds;
	}
}
