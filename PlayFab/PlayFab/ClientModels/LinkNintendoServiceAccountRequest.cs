using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200035F RID: 863
	[Serializable]
	public class LinkNintendoServiceAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x040011B9 RID: 4537
		public Dictionary<string, string> CustomTags;

		// Token: 0x040011BA RID: 4538
		public bool? ForceLink;

		// Token: 0x040011BB RID: 4539
		public string IdentityToken;
	}
}
