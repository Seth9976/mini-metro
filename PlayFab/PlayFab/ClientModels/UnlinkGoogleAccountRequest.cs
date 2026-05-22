using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003DE RID: 990
	[Serializable]
	public class UnlinkGoogleAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x040013D7 RID: 5079
		public Dictionary<string, string> CustomTags;
	}
}
