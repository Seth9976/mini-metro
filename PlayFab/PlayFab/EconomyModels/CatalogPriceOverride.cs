using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001BE RID: 446
	[Serializable]
	public class CatalogPriceOverride : PlayFabBaseModel
	{
		// Token: 0x04000919 RID: 2329
		public List<CatalogPriceAmountOverride> Amounts;
	}
}
