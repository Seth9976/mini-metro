using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000B0 RID: 176
	[Serializable]
	public class FindFriendLobbiesResult : PlayFabResultCommon
	{
		// Token: 0x04000572 RID: 1394
		public List<FriendLobbySummary> Lobbies;

		// Token: 0x04000573 RID: 1395
		public PaginationResponse Pagination;
	}
}
