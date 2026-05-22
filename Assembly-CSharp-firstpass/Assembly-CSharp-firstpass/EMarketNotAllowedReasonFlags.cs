using System;

namespace Steamworks
{
	// Token: 0x0200014F RID: 335
	[Flags]
	public enum EMarketNotAllowedReasonFlags
	{
		// Token: 0x04000927 RID: 2343
		k_EMarketNotAllowedReason_None = 0,
		// Token: 0x04000928 RID: 2344
		k_EMarketNotAllowedReason_TemporaryFailure = 1,
		// Token: 0x04000929 RID: 2345
		k_EMarketNotAllowedReason_AccountDisabled = 2,
		// Token: 0x0400092A RID: 2346
		k_EMarketNotAllowedReason_AccountLockedDown = 4,
		// Token: 0x0400092B RID: 2347
		k_EMarketNotAllowedReason_AccountLimited = 8,
		// Token: 0x0400092C RID: 2348
		k_EMarketNotAllowedReason_TradeBanned = 16,
		// Token: 0x0400092D RID: 2349
		k_EMarketNotAllowedReason_AccountNotTrusted = 32,
		// Token: 0x0400092E RID: 2350
		k_EMarketNotAllowedReason_SteamGuardNotEnabled = 64,
		// Token: 0x0400092F RID: 2351
		k_EMarketNotAllowedReason_SteamGuardOnlyRecentlyEnabled = 128,
		// Token: 0x04000930 RID: 2352
		k_EMarketNotAllowedReason_RecentPasswordReset = 256,
		// Token: 0x04000931 RID: 2353
		k_EMarketNotAllowedReason_NewPaymentMethod = 512,
		// Token: 0x04000932 RID: 2354
		k_EMarketNotAllowedReason_InvalidCookie = 1024,
		// Token: 0x04000933 RID: 2355
		k_EMarketNotAllowedReason_UsingNewDevice = 2048,
		// Token: 0x04000934 RID: 2356
		k_EMarketNotAllowedReason_RecentSelfRefund = 4096,
		// Token: 0x04000935 RID: 2357
		k_EMarketNotAllowedReason_NewPaymentMethodCannotBeVerified = 8192,
		// Token: 0x04000936 RID: 2358
		k_EMarketNotAllowedReason_NoRecentPurchases = 16384,
		// Token: 0x04000937 RID: 2359
		k_EMarketNotAllowedReason_AcceptedWalletGift = 32768
	}
}
