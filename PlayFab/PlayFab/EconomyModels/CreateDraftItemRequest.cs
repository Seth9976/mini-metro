using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001C4 RID: 452
	[Serializable]
	public class CreateDraftItemRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A27 RID: 2599
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000A28 RID: 2600
		public CatalogItem Item;

		// Token: 0x04000A29 RID: 2601
		public bool Publish;
	}
}
