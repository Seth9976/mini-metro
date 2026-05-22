using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002F5 RID: 757
	[Serializable]
	public class GetFriendsListRequest : PlayFabRequestCommon
	{
		// Token: 0x040010CD RID: 4301
		public Dictionary<string, string> CustomTags;

		// Token: 0x040010CE RID: 4302
		public ExternalFriendSources? ExternalPlatformFriends;

		// Token: 0x040010CF RID: 4303
		[Obsolete("Use 'ExternalPlatformFriends' instead", false)]
		public bool? IncludeFacebookFriends;

		// Token: 0x040010D0 RID: 4304
		[Obsolete("Use 'ExternalPlatformFriends' instead", false)]
		public bool? IncludeSteamFriends;

		// Token: 0x040010D1 RID: 4305
		public PlayerProfileViewConstraints ProfileConstraints;

		// Token: 0x040010D2 RID: 4306
		public string XboxToken;
	}
}
