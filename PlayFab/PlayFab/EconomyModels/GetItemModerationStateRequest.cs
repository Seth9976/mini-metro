using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001EA RID: 490
	[Serializable]
	public class GetItemModerationStateRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A87 RID: 2695
		public CatalogAlternateId AlternateId;

		// Token: 0x04000A88 RID: 2696
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000A89 RID: 2697
		public string Id;
	}
}
