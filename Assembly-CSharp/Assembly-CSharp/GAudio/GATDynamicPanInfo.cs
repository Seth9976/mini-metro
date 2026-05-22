using System;
using System.Collections.Generic;

namespace GAudio
{
	// Token: 0x02000464 RID: 1124
	public class GATDynamicPanInfo : AGATPanInfo
	{
		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x06002CE8 RID: 11496 RVA: 0x00107717 File Offset: 0x00105917
		// (set) Token: 0x06002CE9 RID: 11497 RVA: 0x00107720 File Offset: 0x00105920
		public bool Active
		{
			get
			{
				return this._active;
			}
			set
			{
				if (this._active == value)
				{
					return;
				}
				if (this._player != null)
				{
					if (value)
					{
						GATPlayer player = this._player;
						player.onPlayerWillMix = (GATPlayer.OnPlayerAction)Delegate.Combine(player.onPlayerWillMix, new GATPlayer.OnPlayerAction(this.PlayerWillMix));
						GATPlayer player2 = this._player;
						player2.onPlayerDidMix = (GATPlayer.OnPlayerAction)Delegate.Combine(player2.onPlayerDidMix, new GATPlayer.OnPlayerAction(this.PlayerDidMix));
					}
					else
					{
						GATPlayer player3 = this._player;
						player3.onPlayerWillMix = (GATPlayer.OnPlayerAction)Delegate.Remove(player3.onPlayerWillMix, new GATPlayer.OnPlayerAction(this.PlayerWillMix));
						GATPlayer player4 = this._player;
						player4.onPlayerDidMix = (GATPlayer.OnPlayerAction)Delegate.Remove(player4.onPlayerDidMix, new GATPlayer.OnPlayerAction(this.PlayerDidMix));
					}
				}
				this._active = value;
			}
		}

		// Token: 0x06002CEA RID: 11498 RVA: 0x001077F0 File Offset: 0x001059F0
		public GATDynamicPanInfo(GATPlayer player, bool startsActive = true)
		{
			this.channelGains = new List<GATDynamicChannelGain>(GATInfo.NbOfChannels);
			this._indexedChannelGains = new GATDynamicChannelGain[GATInfo.NbOfChannels];
			this._player = player;
			this.Active = startsActive;
		}

		// Token: 0x06002CEB RID: 11499 RVA: 0x00107828 File Offset: 0x00105A28
		public void SetGainForChannel(float gain, int channel)
		{
			if (channel >= this._indexedChannelGains.Length)
			{
				return;
			}
			GATDynamicChannelGain gatdynamicChannelGain = this._indexedChannelGains[channel];
			if (gatdynamicChannelGain == null)
			{
				this._indexedChannelGains[channel] = new GATDynamicChannelGain(channel, gain);
				this.channelGains.Add(this._indexedChannelGains[channel]);
			}
			else
			{
				gatdynamicChannelGain.NextGain = gain;
			}
			this._needsUpdate = true;
		}

		// Token: 0x06002CEC RID: 11500 RVA: 0x0010787F File Offset: 0x00105A7F
		public float GetGainForChannel(int channel)
		{
			if (this._indexedChannelGains[channel] == null)
			{
				return -1f;
			}
			return this._indexedChannelGains[channel].Gain;
		}

		// Token: 0x06002CED RID: 11501 RVA: 0x001078A0 File Offset: 0x00105AA0
		public override void SetGains(float[] gains)
		{
			for (int i = 0; i < gains.Length; i++)
			{
				this.SetGainForChannel(gains[i], i);
			}
		}

		// Token: 0x06002CEE RID: 11502 RVA: 0x001078C5 File Offset: 0x00105AC5
		public void CleanUp()
		{
			this.Active = false;
		}

		// Token: 0x06002CEF RID: 11503 RVA: 0x001078D0 File Offset: 0x00105AD0
		public override void PanMixSample(IGATBufferedSample sample, int length, float[] audioBuffer, float gain = 1f)
		{
			if (gain == 1f)
			{
				for (int i = 0; i < this.channelGains.Count; i++)
				{
					if (this.channelGains[i].ShouldInterpolate && !sample.IsFirstChunk)
					{
						sample.AudioData.SmoothedGainMixToInterlaced(audioBuffer, sample.OffsetInBuffer * GATInfo.NbOfChannels, sample.NextIndex, length, this.channelGains[i]);
					}
					else if (this.channelGains[i].Gain != 0f)
					{
						sample.AudioData.GainMixToInterlaced(audioBuffer, sample.OffsetInBuffer * GATInfo.NbOfChannels, sample.NextIndex, length, this.channelGains[i]);
					}
				}
				return;
			}
			for (int i = 0; i < this.channelGains.Count; i++)
			{
				if (this.channelGains[i].ShouldInterpolate && !sample.IsFirstChunk)
				{
					sample.AudioData.SmoothedGainMixToInterlaced(audioBuffer, sample.OffsetInBuffer * GATInfo.NbOfChannels, sample.NextIndex, length, this.channelGains[i], gain);
				}
				else if (this.channelGains[i].Gain != 0f)
				{
					sample.AudioData.GainMixToInterlaced(audioBuffer, sample.OffsetInBuffer * GATInfo.NbOfChannels, sample.NextIndex, length, this.channelGains[i], gain);
				}
			}
		}

		// Token: 0x06002CF0 RID: 11504 RVA: 0x00107A3C File Offset: 0x00105C3C
		public override void PanMixProcessingBuffer(IGATBufferedSample sample, int length, float[] audioBuffer, float gain = 1f)
		{
			if (gain == 1f)
			{
				for (int i = 0; i < this.channelGains.Count; i++)
				{
					if (this.channelGains[i].ShouldInterpolate && !sample.IsFirstChunk)
					{
						sample.ProcessingBuffer.SmoothedGainMixToInterlaced(audioBuffer, sample.OffsetInBuffer * GATInfo.NbOfChannels, 0, length, this.channelGains[i]);
					}
					else if (this.channelGains[i].Gain != 0f)
					{
						sample.ProcessingBuffer.GainMixToInterlaced(audioBuffer, sample.OffsetInBuffer * GATInfo.NbOfChannels, 0, length, this.channelGains[i]);
					}
				}
				return;
			}
			for (int i = 0; i < this.channelGains.Count; i++)
			{
				if (this.channelGains[i].ShouldInterpolate && !sample.IsFirstChunk)
				{
					sample.ProcessingBuffer.SmoothedGainMixToInterlaced(audioBuffer, sample.OffsetInBuffer * GATInfo.NbOfChannels, 0, length, this.channelGains[i], gain);
				}
				else if (this.channelGains[i].Gain != 0f)
				{
					sample.ProcessingBuffer.GainMixToInterlaced(audioBuffer, sample.OffsetInBuffer * GATInfo.NbOfChannels, 0, length, this.channelGains[i], gain);
				}
			}
		}

		// Token: 0x06002CF1 RID: 11505 RVA: 0x00107B94 File Offset: 0x00105D94
		private void PlayerWillMix()
		{
			if (!this._needsUpdate)
			{
				return;
			}
			for (int i = 0; i < this.channelGains.Count; i++)
			{
				this.channelGains[i].PlayerWillMix();
			}
			this._needsUpdate = false;
		}

		// Token: 0x06002CF2 RID: 11506 RVA: 0x00107BD8 File Offset: 0x00105DD8
		private void PlayerDidMix()
		{
			for (int i = 0; i < this.channelGains.Count; i++)
			{
				this.channelGains[i].PlayerDidMix();
			}
		}

		// Token: 0x04001E39 RID: 7737
		public readonly List<GATDynamicChannelGain> channelGains;

		// Token: 0x04001E3A RID: 7738
		private GATDynamicChannelGain[] _indexedChannelGains;

		// Token: 0x04001E3B RID: 7739
		private GATPlayer _player;

		// Token: 0x04001E3C RID: 7740
		private bool _needsUpdate;

		// Token: 0x04001E3D RID: 7741
		private bool _active;
	}
}
