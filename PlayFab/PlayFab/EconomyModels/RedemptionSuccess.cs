using System;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000219 RID: 537
	[Serializable]
	public class RedemptionSuccess : PlayFabBaseModel
	{
		// Token: 0x04000B22 RID: 2850
		public string MarketplaceTransactionId;

		// Token: 0x04000B23 RID: 2851
		public string OfferId;

		// Token: 0x04000B24 RID: 2852
		public DateTime SuccessTimestamp;
	}
}
