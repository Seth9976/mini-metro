using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000402 RID: 1026
	[Serializable]
	public class UserAccountInfo : PlayFabBaseModel
	{
		// Token: 0x0400140C RID: 5132
		public UserAndroidDeviceInfo AndroidDeviceInfo;

		// Token: 0x0400140D RID: 5133
		public UserAppleIdInfo AppleAccountInfo;

		// Token: 0x0400140E RID: 5134
		public DateTime Created;

		// Token: 0x0400140F RID: 5135
		public UserCustomIdInfo CustomIdInfo;

		// Token: 0x04001410 RID: 5136
		public UserFacebookInfo FacebookInfo;

		// Token: 0x04001411 RID: 5137
		public UserFacebookInstantGamesIdInfo FacebookInstantGamesIdInfo;

		// Token: 0x04001412 RID: 5138
		public UserGameCenterInfo GameCenterInfo;

		// Token: 0x04001413 RID: 5139
		public UserGoogleInfo GoogleInfo;

		// Token: 0x04001414 RID: 5140
		public UserGooglePlayGamesInfo GooglePlayGamesInfo;

		// Token: 0x04001415 RID: 5141
		public UserIosDeviceInfo IosDeviceInfo;

		// Token: 0x04001416 RID: 5142
		public UserKongregateInfo KongregateInfo;

		// Token: 0x04001417 RID: 5143
		public UserNintendoSwitchAccountIdInfo NintendoSwitchAccountInfo;

		// Token: 0x04001418 RID: 5144
		public UserNintendoSwitchDeviceIdInfo NintendoSwitchDeviceIdInfo;

		// Token: 0x04001419 RID: 5145
		public List<UserOpenIdInfo> OpenIdInfo;

		// Token: 0x0400141A RID: 5146
		public string PlayFabId;

		// Token: 0x0400141B RID: 5147
		public UserPrivateAccountInfo PrivateInfo;

		// Token: 0x0400141C RID: 5148
		public UserPsnInfo PsnInfo;

		// Token: 0x0400141D RID: 5149
		public UserSteamInfo SteamInfo;

		// Token: 0x0400141E RID: 5150
		public UserTitleInfo TitleInfo;

		// Token: 0x0400141F RID: 5151
		public UserTwitchInfo TwitchInfo;

		// Token: 0x04001420 RID: 5152
		public string Username;

		// Token: 0x04001421 RID: 5153
		public UserXboxInfo XboxInfo;
	}
}
