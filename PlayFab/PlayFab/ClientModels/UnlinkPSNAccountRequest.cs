using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003EA RID: 1002
	[Serializable]
	public class UnlinkPSNAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x040013E1 RID: 5089
		public Dictionary<string, string> CustomTags;
	}
}
