using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000A0 RID: 160
	[Serializable]
	public class DeleteBuildAliasRequest : PlayFabRequestCommon
	{
		// Token: 0x04000533 RID: 1331
		public string AliasId;

		// Token: 0x04000534 RID: 1332
		public Dictionary<string, string> CustomTags;
	}
}
