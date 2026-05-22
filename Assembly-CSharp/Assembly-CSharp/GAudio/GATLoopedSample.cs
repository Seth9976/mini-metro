using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x0200042D RID: 1069
	public class GATLoopedSample : AGATWrappedSample
	{
		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x06002B50 RID: 11088 RVA: 0x00102850 File Offset: 0x00100A50
		// (set) Token: 0x06002B51 RID: 11089 RVA: 0x00102858 File Offset: 0x00100A58
		public bool Loop { get; set; }

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x06002B52 RID: 11090 RVA: 0x00102861 File Offset: 0x00100A61
		// (set) Token: 0x06002B53 RID: 11091 RVA: 0x00102869 File Offset: 0x00100A69
		public int NumberOfLoops { get; set; }

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x06002B54 RID: 11092 RVA: 0x00102872 File Offset: 0x00100A72
		// (set) Token: 0x06002B55 RID: 11093 RVA: 0x0010287A File Offset: 0x00100A7A
		public int CurrentLoop { get; protected set; }

		// Token: 0x06002B56 RID: 11094 RVA: 0x00102883 File Offset: 0x00100A83
		public GATLoopedSample(IGATDataOwner dataOwner, int numberOfLoops = -1, AGATPanInfo panInfo = null)
			: base(dataOwner, panInfo)
		{
			if (numberOfLoops != 0)
			{
				this.Loop = true;
			}
			this.NumberOfLoops = numberOfLoops;
		}

		// Token: 0x06002B57 RID: 11095 RVA: 0x001028A0 File Offset: 0x00100AA0
		protected override bool PlayerWillMixSample(IGATBufferedSample sample, int length, float[] audioBuffer)
		{
			if (sample.IsFirstChunk)
			{
				base.PlayingStatus = AGATWrappedSample.Status.Playing;
			}
			if (base.StopsEarly && AudioSettings.dspTime >= this._endDspTime)
			{
				this._shouldStop = true;
			}
			if (this._shouldStop)
			{
				sample.CacheToProcessingBuffer(length);
				sample.ProcessingBuffer.FadeOut(0, length);
				sample.IsLastChunk = true;
				if (sample.Track != null)
				{
					sample.Track.MixFrom(sample.ProcessingBuffer, 0, sample.OffsetInBuffer, length, sample.PlayingGain);
				}
				else
				{
					sample.PanInfo.PanMixProcessingBuffer(sample, length, audioBuffer, sample.PlayingGain);
				}
				base.PlayingStatus = AGATWrappedSample.Status.ReadyToPlay;
				this.CurrentLoop = 0;
				this._shouldStop = false;
				return false;
			}
			if (sample.IsLastChunk)
			{
				if (this.Loop && (this.NumberOfLoops == -1 || this.CurrentLoop < this.NumberOfLoops))
				{
					int num = GATInfo.AudioBufferSizePerChannel - length;
					sample.IsLastChunk = false;
					sample.AudioData.CopyTo(sample.ProcessingBuffer, 0, sample.NextIndex, length);
					sample.AudioData.CopyTo(sample.ProcessingBuffer, length, 0, num);
					sample.NextIndex = num;
					if (sample.Track != null)
					{
						sample.Track.MixFrom(sample.ProcessingBuffer, 0, sample.OffsetInBuffer, GATInfo.AudioBufferSizePerChannel, sample.PlayingGain);
					}
					else
					{
						sample.PanInfo.PanMixProcessingBuffer(sample, GATInfo.AudioBufferSizePerChannel, audioBuffer, sample.PlayingGain);
					}
					int currentLoop = this.CurrentLoop;
					this.CurrentLoop = currentLoop + 1;
					return false;
				}
				base.PlayingStatus = AGATWrappedSample.Status.ReadyToPlay;
				this.CurrentLoop = 0;
			}
			return true;
		}
	}
}
