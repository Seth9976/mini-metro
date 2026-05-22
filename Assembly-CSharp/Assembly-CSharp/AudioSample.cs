using System;
using GAudio;

// Token: 0x020000EA RID: 234
public class AudioSample
{
	// Token: 0x170001C6 RID: 454
	// (get) Token: 0x0600082C RID: 2092 RVA: 0x00031BE7 File Offset: 0x0002FDE7
	// (set) Token: 0x0600082D RID: 2093 RVA: 0x00031BEF File Offset: 0x0002FDEF
	public Playback Playback { get; set; }

	// Token: 0x0600082E RID: 2094 RVA: 0x00031BF8 File Offset: 0x0002FDF8
	public AudioSample()
	{
		this.id = AudioSample.nextId++;
		this.sample = new GATRealTimeSample(null, this.panInfo);
		this.initialiseTime = -1.0;
	}

	// Token: 0x0600082F RID: 2095 RVA: 0x00031C4C File Offset: 0x0002FE4C
	public bool Initialise(IGATDataOwner sampleData)
	{
		this.Playback = null;
		this.sample.Reset();
		this.sample.SetData(sampleData);
		this.sample.Loop = false;
		this.sample.FadesIn = false;
		this.initialiseTime = AudioSystem.Instance.DspTime;
		return true;
	}

	// Token: 0x170001C7 RID: 455
	// (get) Token: 0x06000830 RID: 2096 RVA: 0x00031CA0 File Offset: 0x0002FEA0
	// (set) Token: 0x06000831 RID: 2097 RVA: 0x00031CA8 File Offset: 0x0002FEA8
	public string Name { get; set; }

	// Token: 0x170001C8 RID: 456
	// (get) Token: 0x06000832 RID: 2098 RVA: 0x00031CB1 File Offset: 0x0002FEB1
	// (set) Token: 0x06000833 RID: 2099 RVA: 0x00031CBE File Offset: 0x0002FEBE
	public bool IsLooping
	{
		get
		{
			return this.sample.Loop;
		}
		set
		{
			this.sample.Loop = value;
			this.Log("IsLooping = {0}", new object[] { value });
		}
	}

	// Token: 0x06000834 RID: 2100 RVA: 0x00031CE6 File Offset: 0x0002FEE6
	public void ElegantStop()
	{
		this.sample.ElegantStop();
		this.Log("ElegantStop", Array.Empty<object>());
	}

	// Token: 0x170001C9 RID: 457
	// (get) Token: 0x06000835 RID: 2101 RVA: 0x00031D03 File Offset: 0x0002FF03
	// (set) Token: 0x06000836 RID: 2102 RVA: 0x00031D10 File Offset: 0x0002FF10
	public bool FadesIn
	{
		get
		{
			return this.sample.FadesIn;
		}
		set
		{
			this.sample.FadesIn = value;
			this.Log("FadesIn = {0}", new object[] { value });
		}
	}

	// Token: 0x170001CA RID: 458
	// (get) Token: 0x06000837 RID: 2103 RVA: 0x00031D38 File Offset: 0x0002FF38
	// (set) Token: 0x06000838 RID: 2104 RVA: 0x00031D45 File Offset: 0x0002FF45
	public double FadeInDuration
	{
		get
		{
			return this.sample.FadeInDuration;
		}
		set
		{
			this.sample.FadeInDuration = value;
			this.Log("FadeInDuration = {0}", new object[] { value });
		}
	}

	// Token: 0x06000839 RID: 2105 RVA: 0x00031D6D File Offset: 0x0002FF6D
	public void FadeOutAndStop(double fadeDuration)
	{
		this.sample.FadeOutAndStop(fadeDuration);
		this.Log("FadeOutAndStop({0})", new object[] { fadeDuration });
	}

	// Token: 0x0600083A RID: 2106 RVA: 0x00031D95 File Offset: 0x0002FF95
	public void ScheduleFadeOut(double fadeStartDspTime, double fadeDuration)
	{
		this.sample.ScheduleFadeOut(fadeStartDspTime, fadeDuration);
		this.Log("ScheduleFadeOut({0}, {1})", new object[] { fadeStartDspTime, fadeDuration });
	}

	// Token: 0x0600083B RID: 2107 RVA: 0x00031DC7 File Offset: 0x0002FFC7
	public void PlayPanned(float gain = 1f)
	{
		this.sample.PlayPanned(gain);
		this.Log("PlayPanned({0})", new object[] { gain });
	}

	// Token: 0x0600083C RID: 2108 RVA: 0x00031DEF File Offset: 0x0002FFEF
	public void PlayScheduled(double dspTime, float gain = 1f)
	{
		this.sample.PlayScheduled(dspTime, gain);
		this.Log("PlayScheduled({0}), Gain {1}", new object[] { dspTime, gain });
	}

	// Token: 0x170001CB RID: 459
	// (get) Token: 0x0600083D RID: 2109 RVA: 0x00031E21 File Offset: 0x00030021
	// (set) Token: 0x0600083E RID: 2110 RVA: 0x00031E2E File Offset: 0x0003002E
	public float FixedPan
	{
		get
		{
			return this.panInfo.FixedPan;
		}
		set
		{
			this.panInfo.DynamicPan = null;
			this.panInfo.FixedPan = value;
		}
	}

	// Token: 0x170001CC RID: 460
	// (get) Token: 0x0600083F RID: 2111 RVA: 0x00031E48 File Offset: 0x00030048
	// (set) Token: 0x06000840 RID: 2112 RVA: 0x00031E55 File Offset: 0x00030055
	public GATDynamicPanInfo DynamicPan
	{
		get
		{
			return this.panInfo.DynamicPan;
		}
		set
		{
			this.panInfo.DynamicPan = value;
		}
	}

	// Token: 0x170001CD RID: 461
	// (get) Token: 0x06000841 RID: 2113 RVA: 0x00031E63 File Offset: 0x00030063
	// (set) Token: 0x06000842 RID: 2114 RVA: 0x00031E71 File Offset: 0x00030071
	public float Pitch
	{
		get
		{
			return (float)this.sample.Pitch;
		}
		set
		{
			this.sample.Pitch = (double)value;
			this.Log("Pitch = {0}", new object[] { value });
		}
	}

	// Token: 0x06000843 RID: 2115 RVA: 0x00031E9A File Offset: 0x0003009A
	public override string ToString()
	{
		return string.Format("[AudioSample: Id={0}, PlayingStatus={1}]", this.id, this.sample.PlayingStatus);
	}

	// Token: 0x170001CE RID: 462
	// (get) Token: 0x06000844 RID: 2116 RVA: 0x00031EC1 File Offset: 0x000300C1
	public bool CanRecycle
	{
		get
		{
			return this.sample.PlayingStatus == AGATWrappedSample.Status.ReadyToPlay && (this.initialiseTime < 0.0 || AudioSystem.Instance.DspTime - this.initialiseTime > 1.0);
		}
	}

	// Token: 0x06000845 RID: 2117 RVA: 0x00031F04 File Offset: 0x00030104
	public void Recycle()
	{
		this.Log("Recycle()", Array.Empty<object>());
		this.panInfo.Recycle();
		this.initialiseTime = -1.0;
		if (this.Playback != null)
		{
			this.Playback.OnSampleRecycled(this);
			this.Playback = null;
		}
	}

	// Token: 0x06000846 RID: 2118 RVA: 0x00004B87 File Offset: 0x00002D87
	private void Log(string message, params object[] args)
	{
	}

	// Token: 0x040004E2 RID: 1250
	private AudioSample.PanInfo panInfo = new AudioSample.PanInfo();

	// Token: 0x040004E3 RID: 1251
	private GATRealTimeSample sample;

	// Token: 0x040004E4 RID: 1252
	private double initialiseTime;

	// Token: 0x040004E5 RID: 1253
	private int id;

	// Token: 0x040004E6 RID: 1254
	private static int nextId = 1;

	// Token: 0x020000EB RID: 235
	public class ChannelGain : GATChannelGain
	{
		// Token: 0x06000848 RID: 2120 RVA: 0x00031F5E File Offset: 0x0003015E
		public ChannelGain(int channel)
			: base(channel, 0.5f)
		{
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x00031F6C File Offset: 0x0003016C
		public void SetGain(float gain)
		{
			this._gain = gain;
		}
	}

	// Token: 0x020000EC RID: 236
	public class PanInfo : AGATPanInfo
	{
		// Token: 0x0600084A RID: 2122 RVA: 0x00031F75 File Offset: 0x00030175
		public PanInfo()
		{
			this.channels[0] = new AudioSample.ChannelGain(0);
			this.channels[1] = new AudioSample.ChannelGain(1);
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x00004B87 File Offset: 0x00002D87
		public void Recycle()
		{
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x0600084C RID: 2124 RVA: 0x00031FA5 File Offset: 0x000301A5
		// (set) Token: 0x0600084D RID: 2125 RVA: 0x00031FB4 File Offset: 0x000301B4
		public float FixedPan
		{
			get
			{
				return this.channels[1].Gain;
			}
			set
			{
				this.dynamicPanInfo = null;
				this.channels[0].SetGain(1f - value);
				this.channels[1].SetGain(value);
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x0600084E RID: 2126 RVA: 0x00031FDF File Offset: 0x000301DF
		// (set) Token: 0x0600084F RID: 2127 RVA: 0x00031FE7 File Offset: 0x000301E7
		public GATDynamicPanInfo DynamicPan
		{
			get
			{
				return this.dynamicPanInfo;
			}
			set
			{
				this.dynamicPanInfo = value;
			}
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x00031FF0 File Offset: 0x000301F0
		public override void PanMixSample(IGATBufferedSample sample, int length, float[] audioBuffer, float gain = 1f)
		{
			if (this.dynamicPanInfo != null)
			{
				this.dynamicPanInfo.PanMixSample(sample, length, audioBuffer, gain);
				return;
			}
			for (int i = 0; i < this.channels.Length; i++)
			{
				sample.AudioData.GainMixToInterlaced(audioBuffer, sample.OffsetInBuffer * GATInfo.NbOfChannels, sample.NextIndex, length, this.channels[i], gain);
			}
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x00032054 File Offset: 0x00030254
		public override void PanMixProcessingBuffer(IGATBufferedSample sample, int length, float[] audioBuffer, float gain = 1f)
		{
			if (this.dynamicPanInfo != null)
			{
				this.dynamicPanInfo.PanMixProcessingBuffer(sample, length, audioBuffer, gain);
				return;
			}
			for (int i = 0; i < this.channels.Length; i++)
			{
				sample.ProcessingBuffer.GainMixToInterlaced(audioBuffer, sample.OffsetInBuffer * GATInfo.NbOfChannels, 0, length, this.channels[i], gain);
			}
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x000320B4 File Offset: 0x000302B4
		public override void SetGains(float[] gains)
		{
			for (int i = 0; i < gains.Length; i++)
			{
				if (i < this.channels.Length)
				{
					this.channels[i].SetGain(gains[i]);
				}
			}
		}

		// Token: 0x040004E8 RID: 1256
		private AudioSample.ChannelGain[] channels = new AudioSample.ChannelGain[2];

		// Token: 0x040004E9 RID: 1257
		private GATDynamicPanInfo dynamicPanInfo;
	}
}
