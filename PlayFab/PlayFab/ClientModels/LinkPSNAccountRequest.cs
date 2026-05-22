using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000363 RID: 867
	[Serializable]
	public class LinkPSNAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x040011C3 RID: 4547
		public string AuthCode;

		// Token: 0x040011C4 RID: 4548
		public Dictionary<string, string> CustomTags;

		// Token: 0x040011C5 RID: 4549
		public bool? ForceLink;

		// Token: 0x040011C6 RID: 4550
		public int? IssuerId;

		// Token: 0x040011C7 RID: 4551
		public string RedirectUri;
	}
}
