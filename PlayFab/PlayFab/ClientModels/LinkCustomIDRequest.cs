using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200034E RID: 846
	[Serializable]
	public class LinkCustomIDRequest : PlayFabRequestCommon
	{
		// Token: 0x04001196 RID: 4502
		public string CustomId;

		// Token: 0x04001197 RID: 4503
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001198 RID: 4504
		public bool? ForceLink;
	}
}
