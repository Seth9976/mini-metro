using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x02000275 RID: 629
	[Serializable]
	public class PushNotificationRegistrationModel : PlayFabBaseModel
	{
		// Token: 0x04000D70 RID: 3440
		public string NotificationEndpointARN;

		// Token: 0x04000D71 RID: 3441
		public PushNotificationPlatform? Platform;
	}
}
