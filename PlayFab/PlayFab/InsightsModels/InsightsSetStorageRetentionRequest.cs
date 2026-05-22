using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.InsightsModels
{
	// Token: 0x02000153 RID: 339
	[Serializable]
	public class InsightsSetStorageRetentionRequest : PlayFabRequestCommon
	{
		// Token: 0x040007A2 RID: 1954
		public Dictionary<string, string> CustomTags;

		// Token: 0x040007A3 RID: 1955
		public int RetentionDays;
	}
}
