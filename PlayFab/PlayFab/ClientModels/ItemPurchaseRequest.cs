using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000349 RID: 841
	[Serializable]
	public class ItemPurchaseRequest : PlayFabBaseModel
	{
		// Token: 0x04001188 RID: 4488
		public string Annotation;

		// Token: 0x04001189 RID: 4489
		public string ItemId;

		// Token: 0x0400118A RID: 4490
		public uint Quantity;

		// Token: 0x0400118B RID: 4491
		public List<string> UpgradeFromItems;
	}
}
