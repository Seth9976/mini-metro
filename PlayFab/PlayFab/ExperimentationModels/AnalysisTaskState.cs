using System;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x02000185 RID: 389
	public enum AnalysisTaskState
	{
		// Token: 0x0400083A RID: 2106
		Waiting,
		// Token: 0x0400083B RID: 2107
		ReadyForSubmission,
		// Token: 0x0400083C RID: 2108
		SubmittingToPipeline,
		// Token: 0x0400083D RID: 2109
		Running,
		// Token: 0x0400083E RID: 2110
		Completed,
		// Token: 0x0400083F RID: 2111
		Failed,
		// Token: 0x04000840 RID: 2112
		Canceled
	}
}
