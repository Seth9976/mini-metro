using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000387 RID: 903
	[Serializable]
	public class MembershipModel : PlayFabBaseModel
	{
		// Token: 0x0400129F RID: 4767
		public bool IsActive;

		// Token: 0x040012A0 RID: 4768
		public DateTime MembershipExpiration;

		// Token: 0x040012A1 RID: 4769
		public string MembershipId;

		// Token: 0x040012A2 RID: 4770
		public DateTime? OverrideExpiration;

		// Token: 0x040012A3 RID: 4771
		public List<SubscriptionModel> Subscriptions;
	}
}
