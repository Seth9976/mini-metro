using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200035D RID: 861
	[Serializable]
	public class LinkKongregateAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x040011B5 RID: 4533
		public string AuthTicket;

		// Token: 0x040011B6 RID: 4534
		public Dictionary<string, string> CustomTags;

		// Token: 0x040011B7 RID: 4535
		public bool? ForceLink;

		// Token: 0x040011B8 RID: 4536
		public string KongregateId;
	}
}
