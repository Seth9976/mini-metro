using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002F4 RID: 756
	[Serializable]
	public class GetFriendLeaderboardRequest : PlayFabRequestCommon
	{
		// Token: 0x040010C3 RID: 4291
		public Dictionary<string, string> CustomTags;

		// Token: 0x040010C4 RID: 4292
		public ExternalFriendSources? ExternalPlatformFriends;

		// Token: 0x040010C5 RID: 4293
		[Obsolete("Use 'ExternalPlatformFriends' instead", false)]
		public bool? IncludeFacebookFriends;

		// Token: 0x040010C6 RID: 4294
		[Obsolete("Use 'ExternalPlatformFriends' instead", false)]
		public bool? IncludeSteamFriends;

		// Token: 0x040010C7 RID: 4295
		public int? MaxResultsCount;

		// Token: 0x040010C8 RID: 4296
		public PlayerProfileViewConstraints ProfileConstraints;

		// Token: 0x040010C9 RID: 4297
		public int StartPosition;

		// Token: 0x040010CA RID: 4298
		public string StatisticName;

		// Token: 0x040010CB RID: 4299
		public int? Version;

		// Token: 0x040010CC RID: 4300
		public string XboxToken;
	}
}
