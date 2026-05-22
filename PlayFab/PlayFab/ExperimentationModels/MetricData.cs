using System;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x0200019D RID: 413
	[Serializable]
	public class MetricData : PlayFabBaseModel
	{
		// Token: 0x0400087D RID: 2173
		public double ConfidenceIntervalEnd;

		// Token: 0x0400087E RID: 2174
		public double ConfidenceIntervalStart;

		// Token: 0x0400087F RID: 2175
		public float DeltaAbsoluteChange;

		// Token: 0x04000880 RID: 2176
		public float DeltaRelativeChange;

		// Token: 0x04000881 RID: 2177
		public string InternalName;

		// Token: 0x04000882 RID: 2178
		public string Movement;

		// Token: 0x04000883 RID: 2179
		public string Name;

		// Token: 0x04000884 RID: 2180
		public float PMove;

		// Token: 0x04000885 RID: 2181
		public float PValue;

		// Token: 0x04000886 RID: 2182
		public float PValueThreshold;

		// Token: 0x04000887 RID: 2183
		public string StatSigLevel;

		// Token: 0x04000888 RID: 2184
		public float StdDev;

		// Token: 0x04000889 RID: 2185
		public float Value;
	}
}
