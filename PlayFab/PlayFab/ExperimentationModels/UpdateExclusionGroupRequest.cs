using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x020001A3 RID: 419
	[Serializable]
	public class UpdateExclusionGroupRequest : PlayFabRequestCommon
	{
		// Token: 0x0400089C RID: 2204
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400089D RID: 2205
		public string Description;

		// Token: 0x0400089E RID: 2206
		public string ExclusionGroupId;

		// Token: 0x0400089F RID: 2207
		public string Name;
	}
}
