using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001BD RID: 445
	[Serializable]
	public class CatalogPriceOptionsOverride : PlayFabBaseModel
	{
		// Token: 0x04000918 RID: 2328
		public List<CatalogPriceOverride> Prices;
	}
}
