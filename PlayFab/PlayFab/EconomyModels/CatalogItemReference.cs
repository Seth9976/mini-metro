using System;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001B8 RID: 440
	[Serializable]
	public class CatalogItemReference : PlayFabBaseModel
	{
		// Token: 0x0400090E RID: 2318
		public int? Amount;

		// Token: 0x0400090F RID: 2319
		public string Id;

		// Token: 0x04000910 RID: 2320
		public CatalogPriceOptions PriceOptions;
	}
}
