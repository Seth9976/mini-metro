using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002B1 RID: 689
	[Serializable]
	public class CatalogItem : PlayFabBaseModel
	{
		// Token: 0x04000E40 RID: 3648
		public CatalogItemBundleInfo Bundle;

		// Token: 0x04000E41 RID: 3649
		public bool CanBecomeCharacter;

		// Token: 0x04000E42 RID: 3650
		public string CatalogVersion;

		// Token: 0x04000E43 RID: 3651
		public CatalogItemConsumableInfo Consumable;

		// Token: 0x04000E44 RID: 3652
		public CatalogItemContainerInfo Container;

		// Token: 0x04000E45 RID: 3653
		public string CustomData;

		// Token: 0x04000E46 RID: 3654
		public string Description;

		// Token: 0x04000E47 RID: 3655
		public string DisplayName;

		// Token: 0x04000E48 RID: 3656
		public int InitialLimitedEditionCount;

		// Token: 0x04000E49 RID: 3657
		public bool IsLimitedEdition;

		// Token: 0x04000E4A RID: 3658
		public bool IsStackable;

		// Token: 0x04000E4B RID: 3659
		public bool IsTradable;

		// Token: 0x04000E4C RID: 3660
		public string ItemClass;

		// Token: 0x04000E4D RID: 3661
		public string ItemId;

		// Token: 0x04000E4E RID: 3662
		public string ItemImageUrl;

		// Token: 0x04000E4F RID: 3663
		public Dictionary<string, uint> RealCurrencyPrices;

		// Token: 0x04000E50 RID: 3664
		public List<string> Tags;

		// Token: 0x04000E51 RID: 3665
		public Dictionary<string, uint> VirtualCurrencyPrices;
	}
}
