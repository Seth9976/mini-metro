using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x0200018A RID: 394
	[Serializable]
	public class DeleteExclusionGroupRequest : PlayFabRequestCommon
	{
		// Token: 0x04000851 RID: 2129
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000852 RID: 2130
		public string ExclusionGroupId;
	}
}
