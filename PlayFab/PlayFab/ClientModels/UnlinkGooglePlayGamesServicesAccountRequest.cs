using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003E0 RID: 992
	[Serializable]
	public class UnlinkGooglePlayGamesServicesAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x040013D8 RID: 5080
		public Dictionary<string, string> CustomTags;
	}
}
