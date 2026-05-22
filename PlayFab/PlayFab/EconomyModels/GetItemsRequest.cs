using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001F4 RID: 500
	[Serializable]
	public class GetItemsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000AA5 RID: 2725
		public List<CatalogAlternateId> AlternateIds;

		// Token: 0x04000AA6 RID: 2726
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000AA7 RID: 2727
		public EntityKey Entity;

		// Token: 0x04000AA8 RID: 2728
		public List<string> Ids;
	}
}
