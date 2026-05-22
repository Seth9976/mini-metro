using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002BB RID: 699
	[Serializable]
	public class ConfirmPurchaseResult : PlayFabResultCommon
	{
		// Token: 0x04000E70 RID: 3696
		public List<ItemInstance> Items;

		// Token: 0x04000E71 RID: 3697
		public string OrderId;

		// Token: 0x04000E72 RID: 3698
		public DateTime PurchaseDate;
	}
}
