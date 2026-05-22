using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x0200026C RID: 620
	[Serializable]
	public class MembershipModel : PlayFabBaseModel
	{
		// Token: 0x04000D3D RID: 3389
		public bool IsActive;

		// Token: 0x04000D3E RID: 3390
		public DateTime MembershipExpiration;

		// Token: 0x04000D3F RID: 3391
		public string MembershipId;

		// Token: 0x04000D40 RID: 3392
		public DateTime? OverrideExpiration;

		// Token: 0x04000D41 RID: 3393
		public List<SubscriptionModel> Subscriptions;
	}
}
