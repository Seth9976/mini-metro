using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002DA RID: 730
	[Serializable]
	public class FriendInfo : PlayFabBaseModel
	{
		// Token: 0x0400106E RID: 4206
		public UserFacebookInfo FacebookInfo;

		// Token: 0x0400106F RID: 4207
		public string FriendPlayFabId;

		// Token: 0x04001070 RID: 4208
		public UserGameCenterInfo GameCenterInfo;

		// Token: 0x04001071 RID: 4209
		public PlayerProfileModel Profile;

		// Token: 0x04001072 RID: 4210
		public UserPsnInfo PSNInfo;

		// Token: 0x04001073 RID: 4211
		public UserSteamInfo SteamInfo;

		// Token: 0x04001074 RID: 4212
		public List<string> Tags;

		// Token: 0x04001075 RID: 4213
		public string TitleDisplayName;

		// Token: 0x04001076 RID: 4214
		public string Username;

		// Token: 0x04001077 RID: 4215
		public UserXboxInfo XboxInfo;
	}
}
