using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200039C RID: 924
	[Serializable]
	public class PushNotificationRegistrationModel : PlayFabBaseModel
	{
		// Token: 0x0400130B RID: 4875
		public string NotificationEndpointARN;

		// Token: 0x0400130C RID: 4876
		public PushNotificationPlatform? Platform;
	}
}
