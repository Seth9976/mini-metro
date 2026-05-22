using System;

namespace GAudio
{
	// Token: 0x0200040F RID: 1039
	public interface IGATBiQuadFilterPeak
	{
		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x06002A45 RID: 10821
		// (set) Token: 0x06002A46 RID: 10822
		[FloatPropertyRange(20f, 5000f)]
		float Freq { get; set; }

		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x06002A47 RID: 10823
		// (set) Token: 0x06002A48 RID: 10824
		[FloatPropertyRange(0.5f, 16f)]
		double Q { get; set; }

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x06002A49 RID: 10825
		// (set) Token: 0x06002A4A RID: 10826
		[FloatPropertyRange(-50f, 50f)]
		float PeakGain { get; set; }

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x06002A4B RID: 10827
		// (set) Token: 0x06002A4C RID: 10828
		[FloatPropertyRange(0f, 1f)]
		float Mix { get; set; }

		// Token: 0x06002A4D RID: 10829
		void SetParams(float frequency, double q, float peakGain);
	}
}
