using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.InsightsModels
{
	// Token: 0x0200014A RID: 330
	[Serializable]
	public class InsightsGetDetailsResponse : PlayFabResultCommon
	{
		// Token: 0x0400077D RID: 1917
		public uint DataUsageMb;

		// Token: 0x0400077E RID: 1918
		public string ErrorMessage;

		// Token: 0x0400077F RID: 1919
		public InsightsGetLimitsResponse Limits;

		// Token: 0x04000780 RID: 1920
		public List<InsightsGetOperationStatusResponse> PendingOperations;

		// Token: 0x04000781 RID: 1921
		public int PerformanceLevel;

		// Token: 0x04000782 RID: 1922
		public int RetentionDays;
	}
}
