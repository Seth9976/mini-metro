using System;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x0200027C RID: 636
	public enum SubscriptionProviderStatus
	{
		// Token: 0x04000D8A RID: 3466
		NoError,
		// Token: 0x04000D8B RID: 3467
		Cancelled,
		// Token: 0x04000D8C RID: 3468
		UnknownError,
		// Token: 0x04000D8D RID: 3469
		BillingError,
		// Token: 0x04000D8E RID: 3470
		ProductUnavailable,
		// Token: 0x04000D8F RID: 3471
		CustomerDidNotAcceptPriceChange,
		// Token: 0x04000D90 RID: 3472
		FreeTrial,
		// Token: 0x04000D91 RID: 3473
		PaymentPending
	}
}
