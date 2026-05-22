using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200039E RID: 926
	[Serializable]
	public class RedeemCouponResult : PlayFabResultCommon
	{
		// Token: 0x04001311 RID: 4881
		public List<ItemInstance> GrantedItems;
	}
}
