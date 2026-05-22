using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001D1 RID: 465
	[Serializable]
	public class DeleteItemRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A3F RID: 2623
		public CatalogAlternateId AlternateId;

		// Token: 0x04000A40 RID: 2624
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000A41 RID: 2625
		public EntityKey Entity;

		// Token: 0x04000A42 RID: 2626
		public string Id;
	}
}
