using System;

namespace GAudio
{
	// Token: 0x02000461 RID: 1121
	public abstract class AGATPanInfo
	{
		// Token: 0x06002CD2 RID: 11474
		public abstract void PanMixSample(IGATBufferedSample sample, int length, float[] audioBuffer, float gain = 1f);

		// Token: 0x06002CD3 RID: 11475
		public abstract void PanMixProcessingBuffer(IGATBufferedSample sample, int length, float[] audioBuffer, float gain = 1f);

		// Token: 0x06002CD4 RID: 11476
		public abstract void SetGains(float[] gains);

		// Token: 0x06002CD5 RID: 11477 RVA: 0x001075E4 File Offset: 0x001057E4
		public void SetStereoPan(float pan)
		{
			this.SetGains(new float[]
			{
				1f - pan,
				pan
			});
		}

		// Token: 0x06002CD6 RID: 11478 RVA: 0x00107600 File Offset: 0x00105800
		public void SetStereoPan(float pan, float gain)
		{
			this.SetGains(new float[]
			{
				(1f - pan) * gain,
				pan * gain
			});
		}
	}
}
