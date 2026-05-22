using System;

namespace GAudio
{
	// Token: 0x0200047F RID: 1151
	public interface IGATProcessedSample : IRetainable, IGATDataOwner
	{
		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x06002E0B RID: 11787
		double Pitch { get; }

		// Token: 0x06002E0C RID: 11788
		IGATBufferedSampleOptions Play(AGATPanInfo panInfo, float gain = 1f, GATPlayer.OnShouldMixSample mixCallback = null);

		// Token: 0x06002E0D RID: 11789
		IGATBufferedSampleOptions Play(GATPlayer player, AGATPanInfo panInfo, float gain = 1f, GATPlayer.OnShouldMixSample mixCallback = null);

		// Token: 0x06002E0E RID: 11790
		IGATBufferedSampleOptions PlayScheduled(double dspTime, AGATPanInfo panInfo, float gain = 1f, GATPlayer.OnShouldMixSample mixCallback = null);

		// Token: 0x06002E0F RID: 11791
		IGATBufferedSampleOptions PlayScheduled(GATPlayer player, double dspTime, AGATPanInfo panInfo, float gain = 1f, GATPlayer.OnShouldMixSample mixCallback = null);

		// Token: 0x06002E10 RID: 11792
		IGATBufferedSampleOptions Play(int trackNb, float gain = 1f, GATPlayer.OnShouldMixSample mixCallback = null);

		// Token: 0x06002E11 RID: 11793
		IGATBufferedSampleOptions Play(GATPlayer player, int trackNb, float gain = 1f, GATPlayer.OnShouldMixSample mixCallback = null);

		// Token: 0x06002E12 RID: 11794
		IGATBufferedSampleOptions PlayScheduled(double dspTime, int trackNb, float gain = 1f, GATPlayer.OnShouldMixSample mixCallback = null);

		// Token: 0x06002E13 RID: 11795
		IGATBufferedSampleOptions PlayScheduled(GATPlayer player, double dspTime, int trackNb, float gain = 1f, GATPlayer.OnShouldMixSample mixCallback = null);

		// Token: 0x06002E14 RID: 11796
		void UpdateAudioData();
	}
}
