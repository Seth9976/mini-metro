using System;

namespace GAudio
{
	// Token: 0x02000470 RID: 1136
	public interface IGATPulseInfo
	{
		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x06002D62 RID: 11618
		double PulseDspTime { get; }

		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x06002D63 RID: 11619
		double PulseDuration { get; }

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x06002D64 RID: 11620
		int StepIndex { get; }

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x06002D65 RID: 11621
		int NbOfSteps { get; }

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x06002D66 RID: 11622
		bool PulseDidChange { get; }

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x06002D67 RID: 11623
		IGATPulseSender PulseSender { get; }
	}
}
