using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002BA RID: 698
	[Serializable]
	public class ConfirmPurchaseRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E6E RID: 3694
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000E6F RID: 3695
		public string OrderId;
	}
}
