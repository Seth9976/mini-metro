using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003D5 RID: 981
	[Serializable]
	public class UnlinkAppleRequest : PlayFabRequestCommon
	{
		// Token: 0x040013D0 RID: 5072
		public Dictionary<string, string> CustomTags;
	}
}
