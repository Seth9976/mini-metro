using System;

namespace GAudio
{
	// Token: 0x0200040A RID: 1034
	public interface IGATAudialSimpleDelay
	{
		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x06002A0B RID: 10763
		// (set) Token: 0x06002A0C RID: 10764
		[FloatPropertyRange(10f, 3000f)]
		float DelayMS { get; set; }

		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x06002A0D RID: 10765
		// (set) Token: 0x06002A0E RID: 10766
		[FloatPropertyRange(0f, 1f)]
		float DryWet { get; set; }

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x06002A0F RID: 10767
		// (set) Token: 0x06002A10 RID: 10768
		[FloatPropertyRange(0.1f, 1f)]
		float Decay { get; set; }
	}
}
