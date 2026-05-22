using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000342 RID: 834
	[Serializable]
	public class GetUserInventoryRequest : PlayFabRequestCommon
	{
		// Token: 0x0400116A RID: 4458
		public Dictionary<string, string> CustomTags;
	}
}
