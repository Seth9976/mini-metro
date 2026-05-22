using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000343 RID: 835
	[Serializable]
	public class GetUserInventoryResult : PlayFabResultCommon
	{
		// Token: 0x0400116B RID: 4459
		public List<ItemInstance> Inventory;

		// Token: 0x0400116C RID: 4460
		public Dictionary<string, int> VirtualCurrency;

		// Token: 0x0400116D RID: 4461
		public Dictionary<string, VirtualCurrencyRechargeTime> VirtualCurrencyRechargeTimes;
	}
}
