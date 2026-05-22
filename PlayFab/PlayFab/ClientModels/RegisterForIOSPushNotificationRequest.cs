using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003A2 RID: 930
	[Serializable]
	public class RegisterForIOSPushNotificationRequest : PlayFabRequestCommon
	{
		// Token: 0x04001321 RID: 4897
		public string ConfirmationMessage;

		// Token: 0x04001322 RID: 4898
		public string DeviceToken;

		// Token: 0x04001323 RID: 4899
		public bool? SendPushNotificationConfirmation;
	}
}
