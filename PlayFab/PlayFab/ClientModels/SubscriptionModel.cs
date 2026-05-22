using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003C8 RID: 968
	[Serializable]
	public class SubscriptionModel : PlayFabBaseModel
	{
		// Token: 0x04001382 RID: 4994
		public DateTime Expiration;

		// Token: 0x04001383 RID: 4995
		public DateTime InitialSubscriptionTime;

		// Token: 0x04001384 RID: 4996
		public bool IsActive;

		// Token: 0x04001385 RID: 4997
		public SubscriptionProviderStatus? Status;

		// Token: 0x04001386 RID: 4998
		public string SubscriptionId;

		// Token: 0x04001387 RID: 4999
		public string SubscriptionItemId;

		// Token: 0x04001388 RID: 5000
		public string SubscriptionProvider;
	}
}
