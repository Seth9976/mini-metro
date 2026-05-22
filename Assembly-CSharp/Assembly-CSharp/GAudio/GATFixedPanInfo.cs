using System;
using System.Collections.Generic;

namespace GAudio
{
	// Token: 0x02000465 RID: 1125
	public class GATFixedPanInfo : AGATPanInfo
	{
		// Token: 0x06002CF3 RID: 11507 RVA: 0x00107C0C File Offset: 0x00105E0C
		public GATFixedPanInfo(float[] gains)
		{
			if (gains.Length != GATInfo.NbOfChannels)
			{
				throw new GATException("The array of gains should have as many items as there are channels. Use 0f gain in indexes where you need a silent channel.");
			}
			this.channelGains = new List<GATChannelGain>();
			this.SetGains(gains);
		}

		// Token: 0x06002CF4 RID: 11508 RVA: 0x00107C3B File Offset: 0x00105E3B
		public GATFixedPanInfo()
		{
			this.channelGains = new List<GATChannelGain>();
		}

		// Token: 0x06002CF5 RID: 11509 RVA: 0x00107C50 File Offset: 0x00105E50
		public override void SetGains(float[] gains)
		{
			if (this.channelGains.Count != 0)
			{
				throw new GATException("GATFixedPanInfo gains per channel can only be set once. Use GATDynamicPanInfo for dynamic panning.");
			}
			if (gains.Length != GATInfo.NbOfChannels)
			{
				throw new GATException("The array of gains should have as many items as there are channels. Use 0f gain in indexes where you need a silent channel.");
			}
			for (int i = 0; i < GATInfo.NbOfChannels; i++)
			{
				if (gains[i] != 0f)
				{
					this.channelGains.Add(new GATChannelGain(i, gains[i]));
				}
			}
		}

		// Token: 0x06002CF6 RID: 11510 RVA: 0x00107CB8 File Offset: 0x00105EB8
		public override void PanMixSample(IGATBufferedSample sample, int length, float[] audioBuffer, float gain = 1f)
		{
			if (gain == 1f)
			{
				for (int i = 0; i < this.channelGains.Count; i++)
				{
					sample.AudioData.GainMixToInterlaced(audioBuffer, sample.OffsetInBuffer * GATInfo.NbOfChannels, sample.NextIndex, length, this.channelGains[i]);
				}
				return;
			}
			for (int i = 0; i < this.channelGains.Count; i++)
			{
				sample.AudioData.GainMixToInterlaced(audioBuffer, sample.OffsetInBuffer * GATInfo.NbOfChannels, sample.NextIndex, length, this.channelGains[i], gain);
			}
		}

		// Token: 0x06002CF7 RID: 11511 RVA: 0x00107D54 File Offset: 0x00105F54
		public override void PanMixProcessingBuffer(IGATBufferedSample sample, int length, float[] audioBuffer, float gain = 1f)
		{
			if (gain == 1f)
			{
				for (int i = 0; i < this.channelGains.Count; i++)
				{
					sample.ProcessingBuffer.GainMixToInterlaced(audioBuffer, sample.OffsetInBuffer * GATInfo.NbOfChannels, 0, length, this.channelGains[i]);
				}
				return;
			}
			for (int i = 0; i < this.channelGains.Count; i++)
			{
				sample.ProcessingBuffer.GainMixToInterlaced(audioBuffer, sample.OffsetInBuffer * GATInfo.NbOfChannels, 0, length, this.channelGains[i], gain);
			}
		}

		// Token: 0x04001E3E RID: 7742
		public readonly List<GATChannelGain> channelGains;
	}
}
