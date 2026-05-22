using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002C4 RID: 708
	[Serializable]
	public class ConsumeXboxEntitlementsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E85 RID: 3717
		public string CatalogVersion;

		// Token: 0x04000E86 RID: 3718
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000E87 RID: 3719
		public string XboxToken;
	}
}
