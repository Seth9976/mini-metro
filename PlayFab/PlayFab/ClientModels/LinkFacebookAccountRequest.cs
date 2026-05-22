using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000351 RID: 849
	[Serializable]
	public class LinkFacebookAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x0400119D RID: 4509
		public string AccessToken;

		// Token: 0x0400119E RID: 4510
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400119F RID: 4511
		public bool? ForceLink;
	}
}
