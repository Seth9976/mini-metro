using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003EE RID: 1006
	[Serializable]
	public class UnlinkTwitchAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x040013E3 RID: 5091
		public string AccessToken;

		// Token: 0x040013E4 RID: 5092
		public Dictionary<string, string> CustomTags;
	}
}
