using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000203 RID: 515
	[Serializable]
	public class PublishDraftItemRequest : PlayFabRequestCommon
	{
		// Token: 0x04000ACE RID: 2766
		public CatalogAlternateId AlternateId;

		// Token: 0x04000ACF RID: 2767
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000AD0 RID: 2768
		public EntityKey Entity;

		// Token: 0x04000AD1 RID: 2769
		public string ETag;

		// Token: 0x04000AD2 RID: 2770
		public string Id;
	}
}
