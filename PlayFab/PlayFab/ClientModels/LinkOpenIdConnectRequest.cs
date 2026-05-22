using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000362 RID: 866
	[Serializable]
	public class LinkOpenIdConnectRequest : PlayFabRequestCommon
	{
		// Token: 0x040011BF RID: 4543
		public string ConnectionId;

		// Token: 0x040011C0 RID: 4544
		public Dictionary<string, string> CustomTags;

		// Token: 0x040011C1 RID: 4545
		public bool? ForceLink;

		// Token: 0x040011C2 RID: 4546
		public string IdToken;
	}
}
