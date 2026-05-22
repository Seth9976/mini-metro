using System;

namespace PlayFab.ClientModels
{
	// Token: 0x020003D0 RID: 976
	public enum TransactionStatus
	{
		// Token: 0x040013B6 RID: 5046
		CreateCart,
		// Token: 0x040013B7 RID: 5047
		Init,
		// Token: 0x040013B8 RID: 5048
		Approved,
		// Token: 0x040013B9 RID: 5049
		Succeeded,
		// Token: 0x040013BA RID: 5050
		FailedByProvider,
		// Token: 0x040013BB RID: 5051
		DisputePending,
		// Token: 0x040013BC RID: 5052
		RefundPending,
		// Token: 0x040013BD RID: 5053
		Refunded,
		// Token: 0x040013BE RID: 5054
		RefundFailed,
		// Token: 0x040013BF RID: 5055
		ChargedBack,
		// Token: 0x040013C0 RID: 5056
		FailedByUber,
		// Token: 0x040013C1 RID: 5057
		FailedByPlayFab,
		// Token: 0x040013C2 RID: 5058
		Revoked,
		// Token: 0x040013C3 RID: 5059
		TradePending,
		// Token: 0x040013C4 RID: 5060
		Traded,
		// Token: 0x040013C5 RID: 5061
		Upgraded,
		// Token: 0x040013C6 RID: 5062
		StackPending,
		// Token: 0x040013C7 RID: 5063
		Stacked,
		// Token: 0x040013C8 RID: 5064
		Other,
		// Token: 0x040013C9 RID: 5065
		Failed
	}
}
