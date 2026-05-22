using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002A6 RID: 678
	[Serializable]
	public class AddUserVirtualCurrencyRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E1F RID: 3615
		public int Amount;

		// Token: 0x04000E20 RID: 3616
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000E21 RID: 3617
		public string VirtualCurrency;
	}
}
