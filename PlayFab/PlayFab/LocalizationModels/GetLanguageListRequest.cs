using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.LocalizationModels
{
	// Token: 0x02000147 RID: 327
	[Serializable]
	public class GetLanguageListRequest : PlayFabRequestCommon
	{
		// Token: 0x0400077A RID: 1914
		public Dictionary<string, string> CustomTags;
	}
}
