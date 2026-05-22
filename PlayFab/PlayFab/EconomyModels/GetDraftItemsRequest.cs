using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001DE RID: 478
	[Serializable]
	public class GetDraftItemsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A5F RID: 2655
		public List<CatalogAlternateId> AlternateIds;

		// Token: 0x04000A60 RID: 2656
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000A61 RID: 2657
		public EntityKey Entity;

		// Token: 0x04000A62 RID: 2658
		public List<string> Ids;
	}
}
