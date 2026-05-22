using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000353 RID: 851
	[Serializable]
	public class LinkFacebookInstantGamesIdRequest : PlayFabRequestCommon
	{
		// Token: 0x040011A0 RID: 4512
		public Dictionary<string, string> CustomTags;

		// Token: 0x040011A1 RID: 4513
		public string FacebookInstantGamesSignature;

		// Token: 0x040011A2 RID: 4514
		public bool? ForceLink;
	}
}
