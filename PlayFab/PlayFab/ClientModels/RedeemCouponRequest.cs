using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200039D RID: 925
	[Serializable]
	public class RedeemCouponRequest : PlayFabRequestCommon
	{
		// Token: 0x0400130D RID: 4877
		public string CatalogVersion;

		// Token: 0x0400130E RID: 4878
		public string CharacterId;

		// Token: 0x0400130F RID: 4879
		public string CouponCode;

		// Token: 0x04001310 RID: 4880
		public Dictionary<string, string> CustomTags;
	}
}
