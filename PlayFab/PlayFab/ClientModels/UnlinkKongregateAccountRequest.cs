using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003E4 RID: 996
	[Serializable]
	public class UnlinkKongregateAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x040013DB RID: 5083
		public Dictionary<string, string> CustomTags;
	}
}
