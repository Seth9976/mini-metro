using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000C7 RID: 199
	[Serializable]
	public class GetMultiplayerServerDetailsRequest : PlayFabRequestCommon
	{
		// Token: 0x040005C9 RID: 1481
		public Dictionary<string, string> CustomTags;

		// Token: 0x040005CA RID: 1482
		public string SessionId;
	}
}
