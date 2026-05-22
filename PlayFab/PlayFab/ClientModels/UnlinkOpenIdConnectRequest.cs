using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003E9 RID: 1001
	[Serializable]
	public class UnlinkOpenIdConnectRequest : PlayFabRequestCommon
	{
		// Token: 0x040013DF RID: 5087
		public string ConnectionId;

		// Token: 0x040013E0 RID: 5088
		public Dictionary<string, string> CustomTags;
	}
}
