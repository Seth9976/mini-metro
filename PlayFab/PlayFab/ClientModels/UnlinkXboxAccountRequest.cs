using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003F0 RID: 1008
	[Serializable]
	public class UnlinkXboxAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x040013E5 RID: 5093
		public Dictionary<string, string> CustomTags;
	}
}
