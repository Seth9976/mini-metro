using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x02000199 RID: 409
	[Serializable]
	public class GetLatestScorecardRequest : PlayFabRequestCommon
	{
		// Token: 0x04000877 RID: 2167
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000878 RID: 2168
		public string ExperimentId;
	}
}
