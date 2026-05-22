using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000400 RID: 1024
	[Serializable]
	public class UpdateUserTitleDisplayNameRequest : PlayFabRequestCommon
	{
		// Token: 0x04001409 RID: 5129
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400140A RID: 5130
		public string DisplayName;
	}
}
