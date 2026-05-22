using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000359 RID: 857
	[Serializable]
	public class LinkGooglePlayGamesServicesAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x040011AD RID: 4525
		public Dictionary<string, string> CustomTags;

		// Token: 0x040011AE RID: 4526
		public bool? ForceLink;

		// Token: 0x040011AF RID: 4527
		public string ServerAuthCode;
	}
}
