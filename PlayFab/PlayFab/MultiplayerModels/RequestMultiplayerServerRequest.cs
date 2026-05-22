using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000120 RID: 288
	[Serializable]
	public class RequestMultiplayerServerRequest : PlayFabRequestCommon
	{
		// Token: 0x040006E2 RID: 1762
		public BuildAliasParams BuildAliasParams;

		// Token: 0x040006E3 RID: 1763
		public string BuildId;

		// Token: 0x040006E4 RID: 1764
		public Dictionary<string, string> CustomTags;

		// Token: 0x040006E5 RID: 1765
		public List<string> InitialPlayers;

		// Token: 0x040006E6 RID: 1766
		public List<string> PreferredRegions;

		// Token: 0x040006E7 RID: 1767
		public string SessionCookie;

		// Token: 0x040006E8 RID: 1768
		public string SessionId;
	}
}
