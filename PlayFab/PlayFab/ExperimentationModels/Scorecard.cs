using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x0200019E RID: 414
	[Serializable]
	public class Scorecard : PlayFabBaseModel
	{
		// Token: 0x0400088A RID: 2186
		public string DateGenerated;

		// Token: 0x0400088B RID: 2187
		public string Duration;

		// Token: 0x0400088C RID: 2188
		public double EventsProcessed;

		// Token: 0x0400088D RID: 2189
		public string ExperimentId;

		// Token: 0x0400088E RID: 2190
		public string ExperimentName;

		// Token: 0x0400088F RID: 2191
		public AnalysisTaskState? LatestJobStatus;

		// Token: 0x04000890 RID: 2192
		public bool SampleRatioMismatch;

		// Token: 0x04000891 RID: 2193
		public List<ScorecardDataRow> ScorecardDataRows;
	}
}
