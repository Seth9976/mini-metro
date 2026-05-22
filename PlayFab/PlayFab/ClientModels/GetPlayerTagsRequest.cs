using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200030F RID: 783
	[Serializable]
	public class GetPlayerTagsRequest : PlayFabRequestCommon
	{
		// Token: 0x0400111E RID: 4382
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400111F RID: 4383
		public string Namespace;

		// Token: 0x04001120 RID: 4384
		public string PlayFabId;
	}
}
