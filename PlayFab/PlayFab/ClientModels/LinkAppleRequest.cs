using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200034D RID: 845
	[Serializable]
	public class LinkAppleRequest : PlayFabRequestCommon
	{
		// Token: 0x04001193 RID: 4499
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001194 RID: 4500
		public bool? ForceLink;

		// Token: 0x04001195 RID: 4501
		public string IdentityToken;
	}
}
