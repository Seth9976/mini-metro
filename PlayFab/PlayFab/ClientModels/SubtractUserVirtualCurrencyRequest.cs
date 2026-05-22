using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003CA RID: 970
	[Serializable]
	public class SubtractUserVirtualCurrencyRequest : PlayFabRequestCommon
	{
		// Token: 0x04001392 RID: 5010
		public int Amount;

		// Token: 0x04001393 RID: 5011
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001394 RID: 5012
		public string VirtualCurrency;
	}
}
