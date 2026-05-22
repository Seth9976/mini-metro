using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002F6 RID: 758
	[Serializable]
	public class GetFriendsListResult : PlayFabResultCommon
	{
		// Token: 0x040010D3 RID: 4307
		public List<FriendInfo> Friends;
	}
}
