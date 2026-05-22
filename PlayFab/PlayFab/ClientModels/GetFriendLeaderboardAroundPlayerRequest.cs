using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002F2 RID: 754
	[Serializable]
	public class GetFriendLeaderboardAroundPlayerRequest : PlayFabRequestCommon
	{
		// Token: 0x040010B6 RID: 4278
		public Dictionary<string, string> CustomTags;

		// Token: 0x040010B7 RID: 4279
		public ExternalFriendSources? ExternalPlatformFriends;

		// Token: 0x040010B8 RID: 4280
		[Obsolete("Use 'ExternalPlatformFriends' instead", false)]
		public bool? IncludeFacebookFriends;

		// Token: 0x040010B9 RID: 4281
		[Obsolete("Use 'ExternalPlatformFriends' instead", false)]
		public bool? IncludeSteamFriends;

		// Token: 0x040010BA RID: 4282
		public int? MaxResultsCount;

		// Token: 0x040010BB RID: 4283
		public string PlayFabId;

		// Token: 0x040010BC RID: 4284
		public PlayerProfileViewConstraints ProfileConstraints;

		// Token: 0x040010BD RID: 4285
		public string StatisticName;

		// Token: 0x040010BE RID: 4286
		public int? Version;

		// Token: 0x040010BF RID: 4287
		public string XboxToken;
	}
}
