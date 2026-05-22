using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x02000195 RID: 405
	[Serializable]
	public class GetExclusionGroupTrafficRequest : PlayFabRequestCommon
	{
		// Token: 0x04000872 RID: 2162
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000873 RID: 2163
		public string ExclusionGroupId;
	}
}
