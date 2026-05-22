using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001F6 RID: 502
	[Serializable]
	public class GetMicrosoftStoreAccessTokensRequest : PlayFabRequestCommon
	{
		// Token: 0x04000AAA RID: 2730
		public Dictionary<string, string> CustomTags;
	}
}
