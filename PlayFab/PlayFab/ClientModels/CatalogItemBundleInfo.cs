using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002B2 RID: 690
	[Serializable]
	public class CatalogItemBundleInfo : PlayFabBaseModel
	{
		// Token: 0x04000E52 RID: 3666
		public List<string> BundledItems;

		// Token: 0x04000E53 RID: 3667
		public List<string> BundledResultTables;

		// Token: 0x04000E54 RID: 3668
		public Dictionary<string, uint> BundledVirtualCurrencies;
	}
}
