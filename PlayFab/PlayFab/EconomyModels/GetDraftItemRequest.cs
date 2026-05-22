using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001DC RID: 476
	[Serializable]
	public class GetDraftItemRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A5A RID: 2650
		public CatalogAlternateId AlternateId;

		// Token: 0x04000A5B RID: 2651
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000A5C RID: 2652
		public EntityKey Entity;

		// Token: 0x04000A5D RID: 2653
		public string Id;
	}
}
