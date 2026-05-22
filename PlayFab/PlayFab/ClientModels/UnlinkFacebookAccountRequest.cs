using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003D8 RID: 984
	[Serializable]
	public class UnlinkFacebookAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x040013D3 RID: 5075
		public Dictionary<string, string> CustomTags;
	}
}
