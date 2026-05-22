using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x02000193 RID: 403
	[Serializable]
	public class GetExclusionGroupsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000870 RID: 2160
		public Dictionary<string, string> CustomTags;
	}
}
