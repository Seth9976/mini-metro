using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x02000188 RID: 392
	[Serializable]
	public class CreateExperimentRequest : PlayFabRequestCommon
	{
		// Token: 0x04000845 RID: 2117
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000846 RID: 2118
		public string Description;

		// Token: 0x04000847 RID: 2119
		public DateTime? EndDate;

		// Token: 0x04000848 RID: 2120
		public string ExclusionGroupId;

		// Token: 0x04000849 RID: 2121
		public uint? ExclusionGroupTrafficAllocation;

		// Token: 0x0400084A RID: 2122
		public ExperimentType? ExperimentType;

		// Token: 0x0400084B RID: 2123
		public string Name;

		// Token: 0x0400084C RID: 2124
		public string SegmentId;

		// Token: 0x0400084D RID: 2125
		public DateTime StartDate;

		// Token: 0x0400084E RID: 2126
		public List<string> TitlePlayerAccountTestIds;

		// Token: 0x0400084F RID: 2127
		public List<Variant> Variants;
	}
}
