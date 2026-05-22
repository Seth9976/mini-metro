using System;

namespace Unity.Cloud.UserReporting.Client
{
	// Token: 0x02000383 RID: 899
	public class UserReportingClientConfiguration
	{
		// Token: 0x060024DF RID: 9439 RVA: 0x000E40B9 File Offset: 0x000E22B9
		public UserReportingClientConfiguration()
		{
			this.MaximumEventCount = 100;
			this.MaximumMeasureCount = 300;
			this.FramesPerMeasure = 60;
			this.MaximumScreenshotCount = 10;
		}

		// Token: 0x060024E0 RID: 9440 RVA: 0x000E40E4 File Offset: 0x000E22E4
		public UserReportingClientConfiguration(int maximumEventCount, int maximumMeasureCount, int framesPerMeasure, int maximumScreenshotCount)
		{
			this.MaximumEventCount = maximumEventCount;
			this.MaximumMeasureCount = maximumMeasureCount;
			this.FramesPerMeasure = framesPerMeasure;
			this.MaximumScreenshotCount = maximumScreenshotCount;
		}

		// Token: 0x060024E1 RID: 9441 RVA: 0x000E4109 File Offset: 0x000E2309
		public UserReportingClientConfiguration(int maximumEventCount, MetricsGatheringMode metricsGatheringMode, int maximumMeasureCount, int framesPerMeasure, int maximumScreenshotCount)
		{
			this.MaximumEventCount = maximumEventCount;
			this.MetricsGatheringMode = metricsGatheringMode;
			this.MaximumMeasureCount = maximumMeasureCount;
			this.FramesPerMeasure = framesPerMeasure;
			this.MaximumScreenshotCount = maximumScreenshotCount;
		}

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x060024E2 RID: 9442 RVA: 0x000E4136 File Offset: 0x000E2336
		// (set) Token: 0x060024E3 RID: 9443 RVA: 0x000E413E File Offset: 0x000E233E
		public int FramesPerMeasure { get; internal set; }

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x060024E4 RID: 9444 RVA: 0x000E4147 File Offset: 0x000E2347
		// (set) Token: 0x060024E5 RID: 9445 RVA: 0x000E414F File Offset: 0x000E234F
		public int MaximumEventCount { get; internal set; }

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x060024E6 RID: 9446 RVA: 0x000E4158 File Offset: 0x000E2358
		// (set) Token: 0x060024E7 RID: 9447 RVA: 0x000E4160 File Offset: 0x000E2360
		public int MaximumMeasureCount { get; internal set; }

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x060024E8 RID: 9448 RVA: 0x000E4169 File Offset: 0x000E2369
		// (set) Token: 0x060024E9 RID: 9449 RVA: 0x000E4171 File Offset: 0x000E2371
		public int MaximumScreenshotCount { get; internal set; }

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x060024EA RID: 9450 RVA: 0x000E417A File Offset: 0x000E237A
		// (set) Token: 0x060024EB RID: 9451 RVA: 0x000E4182 File Offset: 0x000E2382
		public MetricsGatheringMode MetricsGatheringMode { get; internal set; }
	}
}
