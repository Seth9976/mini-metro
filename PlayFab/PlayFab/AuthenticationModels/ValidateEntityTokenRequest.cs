using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.AuthenticationModels
{
	// Token: 0x02000439 RID: 1081
	[Serializable]
	public class ValidateEntityTokenRequest : PlayFabRequestCommon
	{
		// Token: 0x040017A0 RID: 6048
		public Dictionary<string, string> CustomTags;

		// Token: 0x040017A1 RID: 6049
		public string EntityToken;
	}
}
