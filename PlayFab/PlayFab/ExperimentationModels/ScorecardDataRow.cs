using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x0200019F RID: 415
	[Serializable]
	public class ScorecardDataRow : PlayFabBaseModel
	{
		// Token: 0x04000892 RID: 2194
		public bool IsControl;

		// Token: 0x04000893 RID: 2195
		public Dictionary<string, MetricData> MetricDataRows;

		// Token: 0x04000894 RID: 2196
		public uint PlayerCount;

		// Token: 0x04000895 RID: 2197
		public string VariantName;
	}
}
