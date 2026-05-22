using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x0200045E RID: 1118
	[Serializable]
	public class GATTrack : ScriptableObject, IGATFilterableStream, IGATAudioThreadStreamOwner
	{
		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x06002CAA RID: 11434 RVA: 0x00106FA5 File Offset: 0x001051A5
		public int TrackNb
		{
			get
			{
				return this._trackNb;
			}
		}

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x06002CAB RID: 11435 RVA: 0x00106FAD File Offset: 0x001051AD
		public GATDynamicPanInfo PanInfo
		{
			get
			{
				return this._panInfo;
			}
		}

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x06002CAC RID: 11436 RVA: 0x00106FB5 File Offset: 0x001051B5
		public GATData TrackBuffer
		{
			get
			{
				return this._trackBuffer;
			}
		}

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x06002CAD RID: 11437 RVA: 0x00106FBD File Offset: 0x001051BD
		public GATFiltersHandler FiltersHandler
		{
			get
			{
				return this._filtersHandler;
			}
		}

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x06002CAE RID: 11438 RVA: 0x00106FC5 File Offset: 0x001051C5
		// (set) Token: 0x06002CAF RID: 11439 RVA: 0x00106FCD File Offset: 0x001051CD
		public bool Mute
		{
			get
			{
				return this._nextMute;
			}
			set
			{
				if (this._nextMute != value)
				{
					this._nextMute = value;
					this._shouldToggleMute = true;
				}
			}
		}

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x06002CB0 RID: 11440 RVA: 0x00106FE6 File Offset: 0x001051E6
		// (set) Token: 0x06002CB1 RID: 11441 RVA: 0x00106FF0 File Offset: 0x001051F0
		public float StereoGain
		{
			get
			{
				return this._stereoGain;
			}
			set
			{
				if (value == this._stereoGain)
				{
					return;
				}
				this._stereoGain = value;
				this._gains[0] = (1f - this._stereoPan) * this._stereoGain;
				this._gains[1] = this._stereoPan * this._stereoGain;
				this._panInfo.SetGains(this._gains);
			}
		}

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x06002CB2 RID: 11442 RVA: 0x0010704F File Offset: 0x0010524F
		// (set) Token: 0x06002CB3 RID: 11443 RVA: 0x00107058 File Offset: 0x00105258
		public float StereoPan
		{
			get
			{
				return this._stereoPan;
			}
			set
			{
				if (value == this._stereoPan)
				{
					return;
				}
				this._stereoPan = value;
				this._gains[0] = (1f - this._stereoPan) * this._stereoGain;
				this._gains[1] = this._stereoPan * this._stereoGain;
				this._panInfo.SetGains(this._gains);
			}
		}

		// Token: 0x06002CB4 RID: 11444 RVA: 0x001070B7 File Offset: 0x001052B7
		public float GetGainForChannel(int channel)
		{
			if (channel >= this._gains.Length)
			{
				return -1f;
			}
			return this._gains[channel];
		}

		// Token: 0x06002CB5 RID: 11445 RVA: 0x001070D2 File Offset: 0x001052D2
		public void SetGainForChannel(float gain, int channel)
		{
			if (channel >= this._gains.Length)
			{
				return;
			}
			if (this._gains[channel] == gain)
			{
				return;
			}
			this._gains[channel] = gain;
			this._panInfo.SetGainForChannel(gain, channel);
		}

		// Token: 0x06002CB6 RID: 11446 RVA: 0x00107102 File Offset: 0x00105302
		public bool SubscribeContributor(IGATTrackContributor contributor)
		{
			if (this._contributor == contributor)
			{
				return true;
			}
			if (this._contributor != null)
			{
				return false;
			}
			this._contributor = contributor;
			return true;
		}

		// Token: 0x06002CB7 RID: 11447 RVA: 0x00107121 File Offset: 0x00105321
		public bool UnsubscribeContributor(IGATTrackContributor contributor)
		{
			if (this._contributor == null)
			{
				return true;
			}
			if (this._contributor != contributor)
			{
				return false;
			}
			this._contributor = null;
			return true;
		}

		// Token: 0x06002CB8 RID: 11448 RVA: 0x00107140 File Offset: 0x00105340
		public IGATAudioThreadStream GetAudioThreadStream(int index = 0)
		{
			return this._audioThreadStreamProxy;
		}

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x06002CB9 RID: 11449 RVA: 0x0000F230 File Offset: 0x0000D430
		int IGATAudioThreadStreamOwner.NbOfStreams
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x06002CBA RID: 11450 RVA: 0x00107148 File Offset: 0x00105348
		// (set) Token: 0x06002CBB RID: 11451 RVA: 0x0010714F File Offset: 0x0010534F
		public static int NbOfMixedSamples { get; protected set; }

		// Token: 0x06002CBC RID: 11452 RVA: 0x00107157 File Offset: 0x00105357
		public virtual void OnDisable()
		{
			this._active = false;
			if (this._player != null)
			{
				GATPlayer player = this._player;
				player.onPlayerWillMix = (GATPlayer.OnPlayerAction)Delegate.Remove(player.onPlayerWillMix, new GATPlayer.OnPlayerAction(this.PlayerWillBeginMixing));
			}
		}

		// Token: 0x06002CBD RID: 11453 RVA: 0x00107198 File Offset: 0x00105398
		public virtual void InitTrack(GATPlayer parentPlayer, int trackNb)
		{
			this._player = parentPlayer;
			this._trackNb = trackNb;
			this._filtersHandler = ScriptableObject.CreateInstance<GATFiltersHandler>();
			this._filtersHandler.InitFiltersHandler(1);
			this._gains = new float[GATInfo.NbOfChannels];
			for (int i = 0; i < this._gains.Length; i++)
			{
				this._gains[i] = 0.5f;
			}
			this.OnEnable();
		}

		// Token: 0x06002CBE RID: 11454 RVA: 0x00107200 File Offset: 0x00105400
		public void TrackNbDidChange(int newNb)
		{
			this._trackNb = newNb;
		}

		// Token: 0x06002CBF RID: 11455 RVA: 0x0010720C File Offset: 0x0010540C
		public bool FXAndMixTo(float[] audioBuffer)
		{
			if (!this._active)
			{
				return false;
			}
			bool flag = false;
			if (!this._hasData)
			{
				if (this._bufferIsDirty)
				{
					this._trackBuffer.Clear();
					this._bufferIsDirty = false;
				}
				flag = true;
			}
			if (this._contributor != null)
			{
				flag = !this._contributor.MixToTrack(this._trackBuffer, this._trackNb);
			}
			if (this._filtersHandler.HasFilters && this._filtersHandler.ApplyFilters(this._trackBuffer.ParentArray, this._trackBuffer.MemOffset, GATInfo.AudioBufferSizePerChannel, flag))
			{
				flag = false;
			}
			if (flag)
			{
				this._audioThreadStreamProxy.BroadcastStream(this._trackBuffer.ParentArray, this._trackBuffer.MemOffset, flag);
				return false;
			}
			if (this._shouldToggleMute)
			{
				if (this._nextMute)
				{
					this._trackBuffer.FadeOut(GATInfo.AudioBufferSizePerChannel);
				}
				else
				{
					this._trackBuffer.FadeIn(GATInfo.AudioBufferSizePerChannel);
					this._mute = false;
				}
				this._shouldToggleMute = false;
			}
			this._bufferIsDirty = true;
			this._audioThreadStreamProxy.BroadcastStream(this._trackBuffer.ParentArray, this._trackBuffer.MemOffset, false);
			if (this._mute)
			{
				return false;
			}
			for (int i = 0; i < this._panInfo.channelGains.Count; i++)
			{
				GATDynamicChannelGain gatdynamicChannelGain = this._panInfo.channelGains[i];
				if (gatdynamicChannelGain.ShouldInterpolate)
				{
					this._trackBuffer.SmoothedGainMixToInterlaced(audioBuffer, 0, 0, GATInfo.AudioBufferSizePerChannel, gatdynamicChannelGain);
				}
				else if (gatdynamicChannelGain.Gain != 0f)
				{
					this._trackBuffer.GainMixToInterlaced(audioBuffer, 0, 0, GATInfo.AudioBufferSizePerChannel, gatdynamicChannelGain);
				}
			}
			if (this._nextMute)
			{
				this._mute = true;
			}
			return !flag;
		}

		// Token: 0x06002CC0 RID: 11456 RVA: 0x001073C0 File Offset: 0x001055C0
		public void MixFrom(GATData data, int index, int offsetInBuffer, int length, float gain = 1f)
		{
			if (!this._active)
			{
				return;
			}
			if (this._bufferIsDirty)
			{
				if (offsetInBuffer + length < GATInfo.AudioBufferSizePerChannel || offsetInBuffer > 0)
				{
					this._trackBuffer.Clear();
				}
				if (gain == 1f)
				{
					data.CopyTo(this._trackBuffer, offsetInBuffer, index, length);
				}
				else
				{
					data.CopyGainTo(this._trackBuffer, index, offsetInBuffer, length, gain);
				}
				this._bufferIsDirty = false;
			}
			else if (gain == 1f)
			{
				data.MixTo(this._trackBuffer, offsetInBuffer, index, length);
			}
			else
			{
				data.GainMixTo(this._trackBuffer, index, offsetInBuffer, length, gain);
			}
			GATTrack.NbOfMixedSamples++;
			this._hasData = true;
		}

		// Token: 0x06002CC1 RID: 11457 RVA: 0x00107470 File Offset: 0x00105670
		protected virtual void OnEnable()
		{
			if (GATInfo.NbOfChannels == 0)
			{
				return;
			}
			if (this._player != null)
			{
				this._panInfo = new GATDynamicPanInfo(this._player, true);
				this._panInfo.SetGains(this._gains);
				this._trackBuffer = GATManager.GetFixedDataContainer(GATInfo.AudioBufferSizePerChannel, "track" + this.TrackNb.ToString() + " buffer");
				this._audioThreadStreamProxy = new GATAudioThreadStreamProxy(GATInfo.AudioBufferSizePerChannel, 1, this._trackBuffer.GetPointer(), this._trackBuffer.MemOffset, "Track " + this._trackNb.ToString() + " stream");
				GATPlayer player = this._player;
				player.onPlayerWillMix = (GATPlayer.OnPlayerAction)Delegate.Combine(player.onPlayerWillMix, new GATPlayer.OnPlayerAction(this.PlayerWillBeginMixing));
				this._mute = this._nextMute;
				this._active = true;
			}
		}

		// Token: 0x06002CC2 RID: 11458 RVA: 0x00107564 File Offset: 0x00105764
		private void OnDestroy()
		{
			if (this._panInfo != null)
			{
				this._panInfo.CleanUp();
			}
			if (this._filtersHandler != null)
			{
				if (Application.isPlaying)
				{
					global::UnityEngine.Object.Destroy(this._filtersHandler);
					return;
				}
				global::UnityEngine.Object.DestroyImmediate(this._filtersHandler);
			}
		}

		// Token: 0x06002CC3 RID: 11459 RVA: 0x001075B0 File Offset: 0x001057B0
		private void PlayerWillBeginMixing()
		{
			this._hasData = false;
			GATTrack.NbOfMixedSamples = 0;
		}

		// Token: 0x04001E21 RID: 7713
		[SerializeField]
		protected int _trackNb;

		// Token: 0x04001E22 RID: 7714
		protected GATDynamicPanInfo _panInfo;

		// Token: 0x04001E23 RID: 7715
		protected GATData _trackBuffer;

		// Token: 0x04001E24 RID: 7716
		[SerializeField]
		protected GATFiltersHandler _filtersHandler;

		// Token: 0x04001E25 RID: 7717
		protected IGATTrackContributor _contributor;

		// Token: 0x04001E27 RID: 7719
		[SerializeField]
		protected bool _nextMute;

		// Token: 0x04001E28 RID: 7720
		protected bool _mute;

		// Token: 0x04001E29 RID: 7721
		protected bool _shouldToggleMute;

		// Token: 0x04001E2A RID: 7722
		protected bool _hasData;

		// Token: 0x04001E2B RID: 7723
		protected bool _bufferIsDirty = true;

		// Token: 0x04001E2C RID: 7724
		[SerializeField]
		protected GATPlayer _player;

		// Token: 0x04001E2D RID: 7725
		protected volatile bool _active;

		// Token: 0x04001E2E RID: 7726
		[SerializeField]
		private float[] _gains;

		// Token: 0x04001E2F RID: 7727
		[SerializeField]
		protected float _stereoGain = 1f;

		// Token: 0x04001E30 RID: 7728
		[SerializeField]
		protected float _stereoPan = 0.5f;

		// Token: 0x04001E31 RID: 7729
		protected GATAudioThreadStreamProxy _audioThreadStreamProxy;
	}
}
