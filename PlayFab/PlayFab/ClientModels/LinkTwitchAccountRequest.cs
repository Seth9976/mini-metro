using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000367 RID: 871
	[Serializable]
	public class LinkTwitchAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x040011CB RID: 4555
		public string AccessToken;

		// Token: 0x040011CC RID: 4556
		public Dictionary<string, string> CustomTags;

		// Token: 0x040011CD RID: 4557
		public bool? ForceLink;
	}
}
