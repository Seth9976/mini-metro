using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000357 RID: 855
	[Serializable]
	public class LinkGoogleAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x040011AA RID: 4522
		public Dictionary<string, string> CustomTags;

		// Token: 0x040011AB RID: 4523
		public bool? ForceLink;

		// Token: 0x040011AC RID: 4524
		public string ServerAuthCode;
	}
}
