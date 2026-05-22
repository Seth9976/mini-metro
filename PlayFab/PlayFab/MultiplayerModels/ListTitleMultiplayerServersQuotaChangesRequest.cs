using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000FE RID: 254
	[Serializable]
	public class ListTitleMultiplayerServersQuotaChangesRequest : PlayFabRequestCommon
	{
		// Token: 0x0400065E RID: 1630
		public Dictionary<string, string> CustomTags;
	}
}
