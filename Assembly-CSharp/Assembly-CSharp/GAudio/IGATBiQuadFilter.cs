using System;

namespace GAudio
{
	// Token: 0x0200040D RID: 1037
	public interface IGATBiQuadFilter
	{
		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x06002A2B RID: 10795
		// (set) Token: 0x06002A2C RID: 10796
		[FloatPropertyRange(20f, 5000f)]
		float Freq { get; set; }

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x06002A2D RID: 10797
		// (set) Token: 0x06002A2E RID: 10798
		[FloatPropertyRange(0.5f, 16f)]
		double Q { get; set; }

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x06002A2F RID: 10799
		// (set) Token: 0x06002A30 RID: 10800
		[FloatPropertyRange(0f, 1f)]
		float Mix { get; set; }

		// Token: 0x06002A31 RID: 10801
		void SetParams(float frequency, double q, float peakGain);
	}
}
