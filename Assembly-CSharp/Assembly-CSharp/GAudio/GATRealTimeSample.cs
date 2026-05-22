using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GAudio
{
	// Token: 0x0200042E RID: 1070
	public class GATRealTimeSample : AGATWrappedSample, IDisposable
	{
		// Token: 0x06002B58 RID: 11096 RVA: 0x00102A28 File Offset: 0x00100C28
		public void SetLoopCallback(GATRealTimeSample.SampleWillLoopHandler callback)
		{
			this.onSampleWillLoop = callback;
		}

		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x06002B59 RID: 11097 RVA: 0x00102A31 File Offset: 0x00100C31
		// (set) Token: 0x06002B5A RID: 11098 RVA: 0x00102A39 File Offset: 0x00100C39
		public double Pitch
		{
			get
			{
				return this._pitch;
			}
			set
			{
				if (Math.Abs(value) < 0.01)
				{
					value = 0.01 * (double)Math.Sign(value);
				}
				this._pitch = value;
			}
		}

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x06002B5B RID: 11099 RVA: 0x00102A66 File Offset: 0x00100C66
		// (set) Token: 0x06002B5C RID: 11100 RVA: 0x00102A6E File Offset: 0x00100C6E
		public bool Loop
		{
			get
			{
				return this._loop;
			}
			set
			{
				this._loop = value;
			}
		}

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x06002B5D RID: 11101 RVA: 0x00102A77 File Offset: 0x00100C77
		public int Position
		{
			get
			{
				return this._dataSource.NextIndex;
			}
		}

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06002B5E RID: 11102 RVA: 0x00102A84 File Offset: 0x00100C84
		// (set) Token: 0x06002B5F RID: 11103 RVA: 0x00102A8C File Offset: 0x00100C8C
		public int StartPosition { get; set; }

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x06002B60 RID: 11104 RVA: 0x00102A95 File Offset: 0x00100C95
		// (set) Token: 0x06002B61 RID: 11105 RVA: 0x00102A9D File Offset: 0x00100C9D
		public bool FadesIn { get; set; }

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x06002B62 RID: 11106 RVA: 0x00102AA6 File Offset: 0x00100CA6
		// (set) Token: 0x06002B63 RID: 11107 RVA: 0x00102AAE File Offset: 0x00100CAE
		public double FadeInDuration
		{
			get
			{
				return this._fadeInDuration;
			}
			set
			{
				this._fadeInDuration = value;
			}
		}

		// Token: 0x06002B64 RID: 11108 RVA: 0x00102AB8 File Offset: 0x00100CB8
		public GATRealTimeSample(IGATDataOwner dataOwner, AGATPanInfo ipaninfo = null)
			: base(dataOwner, ipaninfo)
		{
			this._dataSource = new GATDataSource((dataOwner == null) ? null : dataOwner.AudioData);
			this._fader = new GATRealTimeSample.Fader();
		}

		// Token: 0x06002B65 RID: 11109 RVA: 0x00102B18 File Offset: 0x00100D18
		[Obsolete("Obsolete ctor: canPitchShift parameter is now obsolete. Please use GATLoopedSample if you need to monitor and smoothly stop playback without pitch shift.")]
		public GATRealTimeSample(IGATDataOwner dataOwner, bool canPitchShift, AGATPanInfo ipaninfo = null)
			: base(dataOwner, ipaninfo)
		{
			Debug.LogWarning("Obsolete ctor: canPitchShift parameter is now obsolete. Please use GATLoopedSample if you need to monitor and smoothly stop playback without pitch shift.");
			this._dataSource = new GATDataSource(dataOwner.AudioData);
			this._fader = new GATRealTimeSample.Fader();
		}

		// Token: 0x06002B66 RID: 11110 RVA: 0x00102B7C File Offset: 0x00100D7C
		public void FadeOutAndStop(double fadeDuration)
		{
			if (base.PlayingStatus == AGATWrappedSample.Status.Playing)
			{
				if (this._shouldFade)
				{
					this._fader.SetFadeInfo(new GATRealTimeSample.FadeInfo(0f, fadeDuration));
				}
				else
				{
					this._fader.SetFadeInfo(new GATRealTimeSample.FadeInfo(1f, 0f, fadeDuration, 0.0));
				}
				this._shouldFade = true;
				return;
			}
			if (base.PlayingStatus == AGATWrappedSample.Status.Scheduled)
			{
				this._shouldAbort = true;
			}
		}

		// Token: 0x06002B67 RID: 11111 RVA: 0x00102BEE File Offset: 0x00100DEE
		public void ScheduleFadeOut(double fadeStartDspTime, double fadeDuration)
		{
			if (fadeStartDspTime < AudioSettings.dspTime)
			{
				this.FadeOutAndStop(fadeDuration);
				return;
			}
			this._scheduledFade = new GATRealTimeSample.FadeInfo(1f, 0f, fadeDuration, fadeStartDspTime);
		}

		// Token: 0x06002B68 RID: 11112 RVA: 0x00102C18 File Offset: 0x00100E18
		public AGATMonoFilter AddFilter<T>() where T : AGATMonoFilter
		{
			AGATMonoFilter agatmonoFilter = ScriptableObject.CreateInstance<T>();
			this._filters.Add(agatmonoFilter);
			return agatmonoFilter;
		}

		// Token: 0x06002B69 RID: 11113 RVA: 0x00102C40 File Offset: 0x00100E40
		public AGATMonoFilter AddFilter<T>(int index) where T : AGATMonoFilter
		{
			if (index > this._filters.Count)
			{
				index = this._filters.Count;
			}
			AGATMonoFilter agatmonoFilter = ScriptableObject.CreateInstance<T>();
			this._filters.Insert(index, agatmonoFilter);
			return agatmonoFilter;
		}

		// Token: 0x06002B6A RID: 11114 RVA: 0x00102C81 File Offset: 0x00100E81
		public AGATMonoFilter GetFilter(int index)
		{
			if (index >= this._filters.Count)
			{
				return null;
			}
			return this._filters[index];
		}

		// Token: 0x06002B6B RID: 11115 RVA: 0x00102CA0 File Offset: 0x00100EA0
		public void ResetFilters()
		{
			for (int i = 0; i < this._filters.Count; i++)
			{
				this._filters[i].ResetFilter();
			}
		}

		// Token: 0x06002B6C RID: 11116 RVA: 0x00102CD4 File Offset: 0x00100ED4
		public void RemoveFilter(AGATMonoFilter filter)
		{
			this._filters.Remove(filter);
		}

		// Token: 0x06002B6D RID: 11117 RVA: 0x00102CE3 File Offset: 0x00100EE3
		public void Seek(int samplePos)
		{
			this._dataSource.Seek(samplePos);
			if (base.PlayingStatus == AGATWrappedSample.Status.ReadyToPlay)
			{
				this.StartPosition = samplePos;
			}
		}

		// Token: 0x06002B6E RID: 11118 RVA: 0x00102D00 File Offset: 0x00100F00
		public void SetData(IGATDataOwner dataOwner)
		{
			if (this._dataOwner == dataOwner)
			{
				return;
			}
			if (base.PlayingStatus != AGATWrappedSample.Status.ReadyToPlay)
			{
				return;
			}
			this._dataOwner = dataOwner;
			this._dataSource.SetData(this._dataOwner.AudioData);
		}

		// Token: 0x06002B6F RID: 11119 RVA: 0x00102D32 File Offset: 0x00100F32
		public void Reset()
		{
			this._shouldFade = false;
			this._shouldAbort = false;
			this._fadeInDuration = 1.0;
		}

		// Token: 0x06002B70 RID: 11120 RVA: 0x00102D54 File Offset: 0x00100F54
		protected override bool PlayerWillMixSample(IGATBufferedSample sample, int length, float[] audioBuffer)
		{
			if (this._shouldAbort)
			{
				this._shouldAbort = false;
				sample.IsLastChunk = true;
				base.PlayingStatus = AGATWrappedSample.Status.ReadyToPlay;
				return false;
			}
			double num = AudioSettings.dspTime;
			if (sample.IsFirstChunk)
			{
				base.PlayingStatus = AGATWrappedSample.Status.Playing;
				sample.NextIndex = 1;
				if (this._pitch < 0.0)
				{
					if (this.StartPosition == 0)
					{
						this.StartPosition = this._dataOwner.AudioData.Count - 2;
					}
				}
				else if (this.StartPosition == this._dataOwner.AudioData.Count - 2)
				{
					this.StartPosition = 0;
				}
				this._dataSource.Seek(this.StartPosition);
				if (this.FadesIn && this._fadeInDuration > 0.0)
				{
					this._fader.SetFadeInfo(new GATRealTimeSample.FadeInfo(0f, 1f, this._fadeInDuration, 0.0));
					this._shouldFade = true;
				}
				StreamWriter streamWriter = GATPlayer.streamWriter;
				if (streamWriter != null)
				{
					streamWriter.WriteLine(string.Format("\t\t... first sample. _pitch = {0}, StartPosition = {1}, FadesIn = {2}, _fadeInDuration = {3}", new object[] { this._pitch, this.StartPosition, this.FadesIn, this._fadeInDuration }));
				}
			}
			else if (this._scheduledFade != null && num + GATInfo.AudioBufferDuration > this._scheduledFade.StartDspTime)
			{
				if (this._shouldFade && this._scheduledFade.FromGain >= 0f)
				{
					this._scheduledFade = new GATRealTimeSample.FadeInfo(this._fader.LastGain, this._scheduledFade.ToGain, this._scheduledFade.Duration, 0.0);
					StreamWriter streamWriter2 = GATPlayer.streamWriter;
					if (streamWriter2 != null)
					{
						streamWriter2.WriteLine("\t\t... adjusting fade.");
					}
				}
				StreamWriter streamWriter3 = GATPlayer.streamWriter;
				if (streamWriter3 != null)
				{
					streamWriter3.WriteLine(string.Format("\t\t... starting scheduled fade. {0} -> {1} over {2} seconds.", this._scheduledFade.FromGain, this._scheduledFade.ToGain, this._scheduledFade.Duration));
				}
				this._fader.SetFadeInfo(this._scheduledFade);
				this._shouldFade = true;
				this._scheduledFade = null;
			}
			bool flag = false;
			int nextIndex = this._dataSource.NextIndex;
			int num2;
			if (this._pitch == 1.0)
			{
				num2 = this._dataSource.GetData(sample.ProcessingBuffer, length, 0, false);
				StreamWriter streamWriter4 = GATPlayer.streamWriter;
				if (streamWriter4 != null)
				{
					streamWriter4.WriteLine(string.Format("\t\t... no pitch shifting. From {0} / {1}, requested {2} samples and fetched {3}.", new object[]
					{
						nextIndex,
						this._dataSource.Length,
						length,
						num2
					}));
				}
			}
			else if (this._pitch == -1.0)
			{
				num2 = this._dataSource.GetData(sample.ProcessingBuffer, length, 0, true);
				StreamWriter streamWriter5 = GATPlayer.streamWriter;
				if (streamWriter5 != null)
				{
					streamWriter5.WriteLine(string.Format("\t\t... reverse pitch. From {0} / {1}, requested {2} samples and fetched {3}.", new object[]
					{
						nextIndex,
						this._dataSource.Length,
						length,
						num2
					}));
				}
			}
			else
			{
				num2 = this._dataSource.GetResampledData(sample.ProcessingBuffer, length, 0, this._pitch, ref flag);
				StreamWriter streamWriter6 = GATPlayer.streamWriter;
				if (streamWriter6 != null)
				{
					streamWriter6.WriteLine(string.Format("\t\t... pitch shifting to {0}. From {1} / {2}, requested {3} samples and fetched {4}, last chunk forced? {5}.", new object[]
					{
						this._pitch,
						nextIndex,
						this._dataSource.Length,
						length,
						num2,
						flag
					}));
				}
			}
			if (base.StopsEarly && num >= this._endDspTime)
			{
				this._shouldStop = true;
			}
			if (num2 < length || flag)
			{
				if (this._loop)
				{
					if (this.onSampleWillLoop != null && !this.onSampleWillLoop(this))
					{
						StreamWriter streamWriter7 = GATPlayer.streamWriter;
						if (streamWriter7 != null)
						{
							streamWriter7.WriteLine("\t\t... not looping, last chunk.");
						}
						sample.IsLastChunk = true;
					}
					else
					{
						int num3;
						if (this._pitch < 0.0)
						{
							num3 = ((this.StartPosition == 0) ? (this._dataOwner.AudioData.Count - 2) : this.StartPosition);
						}
						else
						{
							num3 = ((this.StartPosition >= this._dataOwner.AudioData.Count - 2) ? 0 : this.StartPosition);
						}
						this._dataSource.Seek(num3);
						if (num2 < length)
						{
							this._dataSource.GetResampledData(sample.ProcessingBuffer, length - num2, num2, this._pitch, ref flag);
							StreamWriter streamWriter8 = GATPlayer.streamWriter;
							if (streamWriter8 != null)
							{
								streamWriter8.WriteLine(string.Format("\t\t... looping, seeking to {0} and fetching {1} more samples.", num3, length - num2));
							}
						}
						num2 = length;
					}
				}
				else
				{
					sample.IsLastChunk = true;
					StreamWriter streamWriter9 = GATPlayer.streamWriter;
					if (streamWriter9 != null)
					{
						streamWriter9.WriteLine("\t\t... last chunk.");
					}
				}
			}
			else if (this._shouldStop)
			{
				StreamWriter streamWriter10 = GATPlayer.streamWriter;
				if (streamWriter10 != null)
				{
					streamWriter10.WriteLine("\t\t... should stop.");
				}
				sample.ProcessingBuffer.FadeOut(0, length);
				sample.IsLastChunk = true;
				this._shouldStop = false;
			}
			if (this._shouldFade)
			{
				if (sample.IsFirstChunk)
				{
					num += (double)sample.OffsetInBuffer / (double)GATInfo.OutputSampleRate;
				}
				int num4 = this._fader.DoFade(sample.ProcessingBuffer, num, num2);
				StreamWriter streamWriter11 = GATPlayer.streamWriter;
				if (streamWriter11 != null)
				{
					streamWriter11.WriteLine(string.Format("\t\t... fading, {0} samples faded from {1}.", num4, num2));
				}
				if (num4 < num2)
				{
					if (this._fader.ToGain == 0f)
					{
						StreamWriter streamWriter12 = GATPlayer.streamWriter;
						if (streamWriter12 != null)
						{
							streamWriter12.WriteLine("\t\t... faded to zero, last chunk.");
						}
						sample.IsLastChunk = true;
						num2 = num4;
					}
					this._shouldFade = false;
				}
			}
			for (int i = 0; i < this._filters.Count; i++)
			{
				this._filters[i].ProcessChunk(sample.ProcessingBuffer.ParentArray, sample.ProcessingBuffer.MemOffset, num2, false);
			}
			if (sample.Track != null)
			{
				sample.Track.MixFrom(sample.ProcessingBuffer, 0, sample.OffsetInBuffer, num2, sample.PlayingGain);
			}
			else
			{
				sample.PanInfo.PanMixProcessingBuffer(sample, num2, audioBuffer, sample.PlayingGain);
			}
			if (sample.IsLastChunk)
			{
				base.PlayingStatus = AGATWrappedSample.Status.ReadyToPlay;
			}
			return false;
		}

		// Token: 0x06002B71 RID: 11121 RVA: 0x001033C4 File Offset: 0x001015C4
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002B72 RID: 11122 RVA: 0x001033D4 File Offset: 0x001015D4
		protected virtual void Dispose(bool explicitly)
		{
			if (this._disposed)
			{
				return;
			}
			if (explicitly)
			{
				this._dataSource.Dispose();
			}
			for (int i = 0; i < this._filters.Count; i++)
			{
				global::UnityEngine.Object.Destroy(this._filters[i]);
			}
			this._disposed = true;
		}

		// Token: 0x06002B73 RID: 11123 RVA: 0x00103428 File Offset: 0x00101628
		~GATRealTimeSample()
		{
			this.Dispose(false);
		}

		// Token: 0x04001D4D RID: 7501
		protected GATRealTimeSample.SampleWillLoopHandler onSampleWillLoop;

		// Token: 0x04001D50 RID: 7504
		protected double _pitch = 1.0;

		// Token: 0x04001D51 RID: 7505
		protected GATDataSource _dataSource;

		// Token: 0x04001D52 RID: 7506
		protected bool _loop;

		// Token: 0x04001D53 RID: 7507
		protected List<AGATMonoFilter> _filters = new List<AGATMonoFilter>();

		// Token: 0x04001D54 RID: 7508
		protected bool _disposed;

		// Token: 0x04001D55 RID: 7509
		protected bool _shouldFade;

		// Token: 0x04001D56 RID: 7510
		protected double _fadeInDuration = 1.0;

		// Token: 0x04001D57 RID: 7511
		protected GATRealTimeSample.FadeInfo _scheduledFade;

		// Token: 0x04001D58 RID: 7512
		private bool _shouldAbort;

		// Token: 0x04001D59 RID: 7513
		private GATRealTimeSample.Fader _fader;

		// Token: 0x0200042F RID: 1071
		// (Invoke) Token: 0x06002B75 RID: 11125
		public delegate bool SampleWillLoopHandler(GATRealTimeSample sample);

		// Token: 0x02000430 RID: 1072
		public class FadeInfo
		{
			// Token: 0x06002B78 RID: 11128 RVA: 0x00103458 File Offset: 0x00101658
			public FadeInfo(float toGain, double duration)
			{
				this.FromGain = -1f;
				this.ToGain = toGain;
				this.Duration = duration;
				this.StartDspTime = 0.0;
			}

			// Token: 0x06002B79 RID: 11129 RVA: 0x00103488 File Offset: 0x00101688
			public FadeInfo(float fromGain, float toGain, double duration, double startDspTime = 0.0)
			{
				this.FromGain = fromGain;
				this.ToGain = toGain;
				this.Duration = duration;
				this.StartDspTime = startDspTime;
			}

			// Token: 0x04001D5A RID: 7514
			public readonly float FromGain;

			// Token: 0x04001D5B RID: 7515
			public readonly float ToGain;

			// Token: 0x04001D5C RID: 7516
			public readonly double StartDspTime;

			// Token: 0x04001D5D RID: 7517
			public readonly double Duration;
		}

		// Token: 0x02000431 RID: 1073
		private class Fader
		{
			// Token: 0x17000A8C RID: 2700
			// (get) Token: 0x06002B7A RID: 11130 RVA: 0x001034AD File Offset: 0x001016AD
			public float ToGain
			{
				get
				{
					return this._toGain;
				}
			}

			// Token: 0x17000A8D RID: 2701
			// (get) Token: 0x06002B7B RID: 11131 RVA: 0x001034B5 File Offset: 0x001016B5
			public float LastGain
			{
				get
				{
					return this._lastGain;
				}
			}

			// Token: 0x06002B7C RID: 11132 RVA: 0x001034BD File Offset: 0x001016BD
			public Fader()
			{
				this._lastGain = 1f;
			}

			// Token: 0x06002B7D RID: 11133 RVA: 0x001034D0 File Offset: 0x001016D0
			public Fader(GATRealTimeSample.FadeInfo info)
			{
				this._lastGain = 1f;
				this.SetFadeInfo(info);
			}

			// Token: 0x06002B7E RID: 11134 RVA: 0x001034EC File Offset: 0x001016EC
			public void SetFadeInfo(GATRealTimeSample.FadeInfo info)
			{
				if (info.FromGain < 0f)
				{
					this._fromGain = this._lastGain;
				}
				else
				{
					this._fromGain = info.FromGain;
				}
				this._toGain = info.ToGain;
				this._duration = info.Duration;
				this._startDspTime = info.StartDspTime;
				this._fadeEndDspTime = this._startDspTime + this._duration;
			}

			// Token: 0x06002B7F RID: 11135 RVA: 0x00103558 File Offset: 0x00101758
			public int DoFade(GATData target, double dspTime, int lengthInSamples)
			{
				int num = 0;
				if (this._startDspTime == 0.0)
				{
					this._startDspTime = dspTime;
					this._fadeEndDspTime = dspTime + this._duration;
				}
				else if (dspTime < this._startDspTime)
				{
					num = (int)((dspTime - this._startDspTime) * (double)GATInfo.OutputSampleRate);
				}
				double num2 = ((double)lengthInSamples - (double)num) / (double)GATInfo.OutputSampleRate;
				if (num2 + dspTime > this._fadeEndDspTime)
				{
					num2 = this._fadeEndDspTime - dspTime;
					if (num2 <= 0.0)
					{
						return 0;
					}
					lengthInSamples = (int)(num2 * (double)GATInfo.OutputSampleRate);
				}
				float num3 = (float)((dspTime - this._startDspTime) / this._duration);
				float num4 = Mathf.Lerp(this._fromGain, this._toGain, num3);
				dspTime += num2;
				num3 = (float)((dspTime - this._startDspTime) / this._duration);
				float num5 = Mathf.Lerp(this._fromGain, this._toGain, num3);
				target.Fade(num4, num5, lengthInSamples - num, num);
				this._lastGain = num5;
				return lengthInSamples;
			}

			// Token: 0x04001D5E RID: 7518
			private float _fromGain;

			// Token: 0x04001D5F RID: 7519
			private float _toGain;

			// Token: 0x04001D60 RID: 7520
			private float _lastGain;

			// Token: 0x04001D61 RID: 7521
			private double _startDspTime;

			// Token: 0x04001D62 RID: 7522
			private double _duration;

			// Token: 0x04001D63 RID: 7523
			private double _fadeEndDspTime;
		}
	}
}
