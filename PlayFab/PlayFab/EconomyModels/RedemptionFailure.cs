using System;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000218 RID: 536
	[Serializable]
	public class RedemptionFailure : PlayFabBaseModel
	{
		// Token: 0x04000B1E RID: 2846
		public string FailureCode;

		// Token: 0x04000B1F RID: 2847
		public string FailureDetails;

		// Token: 0x04000B20 RID: 2848
		public string MarketplaceTransactionId;

		// Token: 0x04000B21 RID: 2849
		public string OfferId;
	}
}
