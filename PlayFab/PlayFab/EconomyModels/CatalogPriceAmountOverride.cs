using System;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001BB RID: 443
	[Serializable]
	public class CatalogPriceAmountOverride : PlayFabBaseModel
	{
		// Token: 0x04000914 RID: 2324
		public int? FixedValue;

		// Token: 0x04000915 RID: 2325
		public string ItemId;

		// Token: 0x04000916 RID: 2326
		public double? Multiplier;
	}
}
