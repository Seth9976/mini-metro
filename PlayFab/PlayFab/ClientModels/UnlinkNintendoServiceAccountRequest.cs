using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003E6 RID: 998
	[Serializable]
	public class UnlinkNintendoServiceAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x040013DC RID: 5084
		public Dictionary<string, string> CustomTags;
	}
}
