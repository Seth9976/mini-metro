using System;

namespace PlayFab.ClientModels
{
	// Token: 0x020003C9 RID: 969
	public enum SubscriptionProviderStatus
	{
		// Token: 0x0400138A RID: 5002
		NoError,
		// Token: 0x0400138B RID: 5003
		Cancelled,
		// Token: 0x0400138C RID: 5004
		UnknownError,
		// Token: 0x0400138D RID: 5005
		BillingError,
		// Token: 0x0400138E RID: 5006
		ProductUnavailable,
		// Token: 0x0400138F RID: 5007
		CustomerDidNotAcceptPriceChange,
		// Token: 0x04001390 RID: 5008
		FreeTrial,
		// Token: 0x04001391 RID: 5009
		PaymentPending
	}
}
