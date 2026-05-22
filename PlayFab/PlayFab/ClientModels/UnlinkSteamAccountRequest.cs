using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003EC RID: 1004
	[Serializable]
	public class UnlinkSteamAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x040013E2 RID: 5090
		public Dictionary<string, string> CustomTags;
	}
}
