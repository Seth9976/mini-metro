using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000BA RID: 186
	[Serializable]
	public class GetBuildAliasRequest : PlayFabRequestCommon
	{
		// Token: 0x0400058E RID: 1422
		public string AliasId;

		// Token: 0x0400058F RID: 1423
		public Dictionary<string, string> CustomTags;
	}
}
