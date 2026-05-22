using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.InsightsModels
{
	// Token: 0x0200014B RID: 331
	[Serializable]
	public class InsightsGetLimitsResponse : PlayFabResultCommon
	{
		// Token: 0x04000783 RID: 1923
		public int DefaultPerformanceLevel;

		// Token: 0x04000784 RID: 1924
		public int DefaultStorageRetentionDays;

		// Token: 0x04000785 RID: 1925
		public int StorageMaxRetentionDays;

		// Token: 0x04000786 RID: 1926
		public int StorageMinRetentionDays;

		// Token: 0x04000787 RID: 1927
		public List<InsightsPerformanceLevel> SubMeters;
	}
}
