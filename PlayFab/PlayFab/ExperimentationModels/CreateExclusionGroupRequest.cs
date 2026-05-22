using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x02000186 RID: 390
	[Serializable]
	public class CreateExclusionGroupRequest : PlayFabRequestCommon
	{
		// Token: 0x04000841 RID: 2113
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000842 RID: 2114
		public string Description;

		// Token: 0x04000843 RID: 2115
		public string Name;
	}
}
