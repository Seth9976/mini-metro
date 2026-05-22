using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x0200018F RID: 399
	[Serializable]
	public class Experiment : PlayFabBaseModel
	{
		// Token: 0x04000859 RID: 2137
		public string Description;

		// Token: 0x0400085A RID: 2138
		public DateTime? EndDate;

		// Token: 0x0400085B RID: 2139
		public string ExclusionGroupId;

		// Token: 0x0400085C RID: 2140
		public uint? ExclusionGroupTrafficAllocation;

		// Token: 0x0400085D RID: 2141
		public ExperimentType? ExperimentType;

		// Token: 0x0400085E RID: 2142
		public string Id;

		// Token: 0x0400085F RID: 2143
		public string Name;

		// Token: 0x04000860 RID: 2144
		public string SegmentId;

		// Token: 0x04000861 RID: 2145
		public DateTime StartDate;

		// Token: 0x04000862 RID: 2146
		public ExperimentState? State;

		// Token: 0x04000863 RID: 2147
		public List<string> TitlePlayerAccountTestIds;

		// Token: 0x04000864 RID: 2148
		public List<Variant> Variants;
	}
}
