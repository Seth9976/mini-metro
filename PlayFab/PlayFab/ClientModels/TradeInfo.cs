using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003CE RID: 974
	[Serializable]
	public class TradeInfo : PlayFabBaseModel
	{
		// Token: 0x040013A0 RID: 5024
		public List<string> AcceptedInventoryInstanceIds;

		// Token: 0x040013A1 RID: 5025
		public string AcceptedPlayerId;

		// Token: 0x040013A2 RID: 5026
		public List<string> AllowedPlayerIds;

		// Token: 0x040013A3 RID: 5027
		public DateTime? CancelledAt;

		// Token: 0x040013A4 RID: 5028
		public DateTime? FilledAt;

		// Token: 0x040013A5 RID: 5029
		public DateTime? InvalidatedAt;

		// Token: 0x040013A6 RID: 5030
		public List<string> OfferedCatalogItemIds;

		// Token: 0x040013A7 RID: 5031
		public List<string> OfferedInventoryInstanceIds;

		// Token: 0x040013A8 RID: 5032
		public string OfferingPlayerId;

		// Token: 0x040013A9 RID: 5033
		public DateTime? OpenedAt;

		// Token: 0x040013AA RID: 5034
		public List<string> RequestedCatalogItemIds;

		// Token: 0x040013AB RID: 5035
		public TradeStatus? Status;

		// Token: 0x040013AC RID: 5036
		public string TradeId;
	}
}
