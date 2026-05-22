using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.InsightsModels
{
	// Token: 0x02000149 RID: 329
	[Serializable]
	public class InsightsEmptyRequest : PlayFabRequestCommon
	{
		// Token: 0x0400077C RID: 1916
		public Dictionary<string, string> CustomTags;
	}
}
