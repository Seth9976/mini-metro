using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000234 RID: 564
	[Serializable]
	public class UpdateCatalogConfigRequest : PlayFabRequestCommon
	{
		// Token: 0x04000B82 RID: 2946
		public CatalogConfig Config;

		// Token: 0x04000B83 RID: 2947
		public Dictionary<string, string> CustomTags;
	}
}
