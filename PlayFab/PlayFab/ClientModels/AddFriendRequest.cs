using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200029C RID: 668
	[Serializable]
	public class AddFriendRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E10 RID: 3600
		public string FriendEmail;

		// Token: 0x04000E11 RID: 3601
		public string FriendPlayFabId;

		// Token: 0x04000E12 RID: 3602
		public string FriendTitleDisplayName;

		// Token: 0x04000E13 RID: 3603
		public string FriendUsername;
	}
}
