using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000389 RID: 905
	[Serializable]
	public class ModifyUserVirtualCurrencyResult : PlayFabResultCommon
	{
		// Token: 0x040012A7 RID: 4775
		public int Balance;

		// Token: 0x040012A8 RID: 4776
		public int BalanceChange;

		// Token: 0x040012A9 RID: 4777
		public string PlayFabId;

		// Token: 0x040012AA RID: 4778
		public string VirtualCurrency;
	}
}
