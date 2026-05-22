using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000424 RID: 1060
	[Serializable]
	public class VirtualCurrencyRechargeTime : PlayFabBaseModel
	{
		// Token: 0x0400148E RID: 5262
		public int RechargeMax;

		// Token: 0x0400148F RID: 5263
		public DateTime RechargeTime;

		// Token: 0x04001490 RID: 5264
		public int SecondsToRecharge;
	}
}
