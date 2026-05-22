using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000AF RID: 175
	[Serializable]
	public class FindFriendLobbiesRequest : PlayFabRequestCommon
	{
		// Token: 0x0400056A RID: 1386
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400056B RID: 1387
		[Obsolete("Use 'ExternalPlatformFriends' instead", false)]
		public bool? ExcludeFacebookFriends;

		// Token: 0x0400056C RID: 1388
		[Obsolete("Use 'ExternalPlatformFriends' instead", false)]
		public bool? ExcludeSteamFriends;

		// Token: 0x0400056D RID: 1389
		public ExternalFriendSources? ExternalPlatformFriends;

		// Token: 0x0400056E RID: 1390
		public string Filter;

		// Token: 0x0400056F RID: 1391
		public string OrderBy;

		// Token: 0x04000570 RID: 1392
		public PaginationRequest Pagination;

		// Token: 0x04000571 RID: 1393
		public string XboxToken;
	}
}
