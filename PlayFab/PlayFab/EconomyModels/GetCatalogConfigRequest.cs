using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001DA RID: 474
	[Serializable]
	public class GetCatalogConfigRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A58 RID: 2648
		public Dictionary<string, string> CustomTags;
	}
}
