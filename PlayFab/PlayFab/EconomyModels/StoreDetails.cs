using System;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000227 RID: 551
	[Serializable]
	public class StoreDetails : PlayFabBaseModel
	{
		// Token: 0x04000B58 RID: 2904
		public FilterOptions FilterOptions;

		// Token: 0x04000B59 RID: 2905
		public CatalogPriceOptionsOverride PriceOptionsOverride;
	}
}
