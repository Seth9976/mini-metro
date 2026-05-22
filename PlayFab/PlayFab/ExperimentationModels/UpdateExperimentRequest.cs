using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x020001A4 RID: 420
	[Serializable]
	public class UpdateExperimentRequest : PlayFabRequestCommon
	{
		// Token: 0x040008A0 RID: 2208
		public Dictionary<string, string> CustomTags;

		// Token: 0x040008A1 RID: 2209
		public string Description;

		// Token: 0x040008A2 RID: 2210
		public DateTime? EndDate;

		// Token: 0x040008A3 RID: 2211
		public string ExclusionGroupId;

		// Token: 0x040008A4 RID: 2212
		public uint? ExclusionGroupTrafficAllocation;

		// Token: 0x040008A5 RID: 2213
		public ExperimentType? ExperimentType;

		// Token: 0x040008A6 RID: 2214
		public string Id;

		// Token: 0x040008A7 RID: 2215
		public string Name;

		// Token: 0x040008A8 RID: 2216
		public string SegmentId;

		// Token: 0x040008A9 RID: 2217
		public DateTime StartDate;

		// Token: 0x040008AA RID: 2218
		public List<string> TitlePlayerAccountTestIds;

		// Token: 0x040008AB RID: 2219
		public List<Variant> Variants;
	}
}
