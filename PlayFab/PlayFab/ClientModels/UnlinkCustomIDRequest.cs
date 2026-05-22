using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003D6 RID: 982
	[Serializable]
	public class UnlinkCustomIDRequest : PlayFabRequestCommon
	{
		// Token: 0x040013D1 RID: 5073
		public string CustomId;

		// Token: 0x040013D2 RID: 5074
		public Dictionary<string, string> CustomTags;
	}
}
