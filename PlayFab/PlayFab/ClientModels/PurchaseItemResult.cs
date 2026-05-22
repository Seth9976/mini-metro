using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000399 RID: 921
	[Serializable]
	public class PurchaseItemResult : PlayFabResultCommon
	{
		// Token: 0x04001303 RID: 4867
		public List<ItemInstance> Items;
	}
}
