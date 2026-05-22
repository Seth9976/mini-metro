using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000236 RID: 566
	[Serializable]
	public class UpdateDraftItemRequest : PlayFabRequestCommon
	{
		// Token: 0x04000B84 RID: 2948
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000B85 RID: 2949
		public CatalogItem Item;

		// Token: 0x04000B86 RID: 2950
		public bool Publish;
	}
}
