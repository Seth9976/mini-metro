using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003F4 RID: 1012
	[Serializable]
	public class UnlockContainerItemResult : PlayFabResultCommon
	{
		// Token: 0x040013EF RID: 5103
		public List<ItemInstance> GrantedItems;

		// Token: 0x040013F0 RID: 5104
		public string UnlockedItemInstanceId;

		// Token: 0x040013F1 RID: 5105
		public string UnlockedWithItemInstanceId;

		// Token: 0x040013F2 RID: 5106
		public Dictionary<string, uint> VirtualCurrency;
	}
}
