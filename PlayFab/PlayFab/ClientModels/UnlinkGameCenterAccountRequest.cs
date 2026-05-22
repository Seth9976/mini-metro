using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003DC RID: 988
	[Serializable]
	public class UnlinkGameCenterAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x040013D6 RID: 5078
		public Dictionary<string, string> CustomTags;
	}
}
