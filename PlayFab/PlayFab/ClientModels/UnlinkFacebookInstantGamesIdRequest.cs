using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003DA RID: 986
	[Serializable]
	public class UnlinkFacebookInstantGamesIdRequest : PlayFabRequestCommon
	{
		// Token: 0x040013D4 RID: 5076
		public Dictionary<string, string> CustomTags;

		// Token: 0x040013D5 RID: 5077
		public string FacebookInstantGamesId;
	}
}
