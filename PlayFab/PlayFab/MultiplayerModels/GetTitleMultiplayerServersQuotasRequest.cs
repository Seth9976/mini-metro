using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000D6 RID: 214
	[Serializable]
	public class GetTitleMultiplayerServersQuotasRequest : PlayFabRequestCommon
	{
		// Token: 0x040005F7 RID: 1527
		public Dictionary<string, string> CustomTags;
	}
}
