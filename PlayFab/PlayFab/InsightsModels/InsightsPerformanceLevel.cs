using System;
using PlayFab.SharedModels;

namespace PlayFab.InsightsModels
{
	// Token: 0x02000151 RID: 337
	[Serializable]
	public class InsightsPerformanceLevel : PlayFabBaseModel
	{
		// Token: 0x04000798 RID: 1944
		public int ActiveEventExports;

		// Token: 0x04000799 RID: 1945
		public int CacheSizeMB;

		// Token: 0x0400079A RID: 1946
		public int Concurrency;

		// Token: 0x0400079B RID: 1947
		public double CreditsPerMinute;

		// Token: 0x0400079C RID: 1948
		public int EventsPerSecond;

		// Token: 0x0400079D RID: 1949
		public int Level;

		// Token: 0x0400079E RID: 1950
		public int MaxMemoryPerQueryMB;

		// Token: 0x0400079F RID: 1951
		public int VirtualCpuCores;
	}
}
