using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x0200027B RID: 635
	[Serializable]
	public class SubscriptionModel : PlayFabBaseModel
	{
		// Token: 0x04000D82 RID: 3458
		public DateTime Expiration;

		// Token: 0x04000D83 RID: 3459
		public DateTime InitialSubscriptionTime;

		// Token: 0x04000D84 RID: 3460
		public bool IsActive;

		// Token: 0x04000D85 RID: 3461
		public SubscriptionProviderStatus? Status;

		// Token: 0x04000D86 RID: 3462
		public string SubscriptionId;

		// Token: 0x04000D87 RID: 3463
		public string SubscriptionItemId;

		// Token: 0x04000D88 RID: 3464
		public string SubscriptionProvider;
	}
}
