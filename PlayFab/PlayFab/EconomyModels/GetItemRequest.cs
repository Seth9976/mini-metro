using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001EE RID: 494
	[Serializable]
	public class GetItemRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A91 RID: 2705
		public CatalogAlternateId AlternateId;

		// Token: 0x04000A92 RID: 2706
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000A93 RID: 2707
		public EntityKey Entity;

		// Token: 0x04000A94 RID: 2708
		public string Id;
	}
}
