using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002EB RID: 747
	[Serializable]
	public class GetCharacterInventoryResult : PlayFabResultCommon
	{
		// Token: 0x040010A8 RID: 4264
		public string CharacterId;

		// Token: 0x040010A9 RID: 4265
		public List<ItemInstance> Inventory;

		// Token: 0x040010AA RID: 4266
		public Dictionary<string, int> VirtualCurrency;

		// Token: 0x040010AB RID: 4267
		public Dictionary<string, VirtualCurrencyRechargeTime> VirtualCurrencyRechargeTimes;
	}
}
