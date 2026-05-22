using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001B9 RID: 441
	[Serializable]
	public class CatalogPrice : PlayFabBaseModel
	{
		// Token: 0x04000911 RID: 2321
		public List<CatalogPriceAmount> Amounts;
	}
}
