using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.InsightsModels
{
	// Token: 0x02000152 RID: 338
	[Serializable]
	public class InsightsSetPerformanceRequest : PlayFabRequestCommon
	{
		// Token: 0x040007A0 RID: 1952
		public Dictionary<string, string> CustomTags;

		// Token: 0x040007A1 RID: 1953
		public int PerformanceLevel;
	}
}
