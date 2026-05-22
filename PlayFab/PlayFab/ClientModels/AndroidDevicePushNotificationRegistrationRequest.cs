using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002AA RID: 682
	[Serializable]
	public class AndroidDevicePushNotificationRegistrationRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E31 RID: 3633
		public string ConfirmationMessage;

		// Token: 0x04000E32 RID: 3634
		public string DeviceToken;

		// Token: 0x04000E33 RID: 3635
		public bool? SendPushNotificationConfirmation;
	}
}
