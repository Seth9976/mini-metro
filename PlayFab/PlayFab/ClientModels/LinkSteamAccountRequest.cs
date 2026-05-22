using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000365 RID: 869
	[Serializable]
	public class LinkSteamAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x040011C8 RID: 4552
		public Dictionary<string, string> CustomTags;

		// Token: 0x040011C9 RID: 4553
		public bool? ForceLink;

		// Token: 0x040011CA RID: 4554
		public string SteamTicket;
	}
}
