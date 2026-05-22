using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000456 RID: 1110
	[RequireComponent(typeof(AudioSource))]
	[ExecuteInEditMode]
	public sealed class GATPlayer : MonoBehaviour, IGATFilterableStream, IGATAudioThreadStreamOwner
	{
		// Token: 0x06002C57 RID: 11351 RVA: 0x00105A8C File Offset: 0x00103C8C
		public IGATBufferedSampleOptions PlayData(GATData sample, int trackNb, float gain = 1f, GATPlayer.OnShouldMixSample mixCallback = null)
		{
			sample.Retain();
			GATPlayer.BufferedSample bufferedSample = this.GetBufferedSample();
			bufferedSample.Init(sample, this._tracks[trackNb], mixCallback, gain);
			GATPlayer.SampleQueue samplesToEnqueue = this._samplesToEnqueue;
			lock (samplesToEnqueue)
			{
				this._samplesToEnqueue.Enqueue(bufferedSample);
			}
			return bufferedSample;
		}

		// Token: 0x06002C58 RID: 11352 RVA: 0x00105AF8 File Offset: 0x00103CF8
		public IGATBufferedSampleOptions PlayData(GATData sample, AGATPanInfo panInfo, float gain = 1f, GATPlayer.OnShouldMixSample mixCallback = null)
		{
			sample.Retain();
			GATPlayer.BufferedSample bufferedSample = this.GetBufferedSample();
			bufferedSample.Init(sample, panInfo, mixCallback, gain);
			GATPlayer.SampleQueue samplesToEnqueue = this._samplesToEnqueue;
			lock (samplesToEnqueue)
			{
				this._samplesToEnqueue.Enqueue(bufferedSample);
			}
			return bufferedSample;
		}

		// Token: 0x06002C59 RID: 11353 RVA: 0x00105B58 File Offset: 0x00103D58
		public IGATBufferedSampleOptions PlayDataScheduled(GATData sample, double dspTime, int trackNb, float gain = 1f, GATPlayer.OnShouldMixSample mixCallback = null)
		{
			if (dspTime < AudioSettings.dspTime + GATInfo.AudioBufferDuration)
			{
				return GATPlayer.BufferedSample.VoidOptions;
			}
			sample.Retain();
			GATPlayer.BufferedSample bufferedSample = this.GetBufferedSample();
			bufferedSample.scheduledDspTime = dspTime;
			bufferedSample.Init(sample, this._tracks[trackNb], mixCallback, gain);
			GATPlayer.SampleQueue scheduledSamples = this._scheduledSamples;
			lock (scheduledSamples)
			{
				this._scheduledSamples.Enqueue(bufferedSample);
			}
			return bufferedSample;
		}

		// Token: 0x06002C5A RID: 11354 RVA: 0x00105BE0 File Offset: 0x00103DE0
		public IGATBufferedSampleOptions PlayDataScheduled(GATData sample, double dspTime, AGATPanInfo panInfo, float gain = 1f, GATPlayer.OnShouldMixSample mixCallback = null)
		{
			if (dspTime < AudioSettings.dspTime + GATInfo.AudioBufferDuration)
			{
				return GATPlayer.BufferedSample.VoidOptions;
			}
			sample.Retain();
			GATPlayer.BufferedSample bufferedSample = this.GetBufferedSample();
			bufferedSample.scheduledDspTime = dspTime;
			bufferedSample.Init(sample, panInfo, mixCallback, gain);
			GATPlayer.SampleQueue scheduledSamples = this._scheduledSamples;
			lock (scheduledSamples)
			{
				this._scheduledSamples.Enqueue(bufferedSample);
			}
			return bufferedSample;
		}

		// Token: 0x06002C5B RID: 11355 RVA: 0x00105C5C File Offset: 0x00103E5C
		public void ClearScheduledSamples()
		{
			GATPlayer.SampleQueue scheduledSamples = this._scheduledSamples;
			lock (scheduledSamples)
			{
				this._scheduledSamples.ReleaseAllAndPool(this);
			}
		}

		// Token: 0x06002C5C RID: 11356 RVA: 0x00105CA4 File Offset: 0x00103EA4
		public void ClearPlayingSamples()
		{
			GATPlayer.SampleQueue samplesToEnqueue = this._samplesToEnqueue;
			lock (samplesToEnqueue)
			{
				this._samplesToEnqueue.ReleaseAllAndPool(this);
			}
			this._releasePlaying = true;
		}

		// Token: 0x06002C5D RID: 11357 RVA: 0x00105CF4 File Offset: 0x00103EF4
		public void Stop()
		{
			this.ClearPlayingSamples();
			this._release = true;
		}

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x06002C5E RID: 11358 RVA: 0x00105D05 File Offset: 0x00103F05
		// (set) Token: 0x06002C5F RID: 11359 RVA: 0x00105D0D File Offset: 0x00103F0D
		public float Gain
		{
			get
			{
				return this._Gain;
			}
			set
			{
				if (value == this._Gain)
				{
					return;
				}
				this._Gain = value;
				if (this._GainFilter != null)
				{
					this._GainFilter.Gain = value;
				}
			}
		}

		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x06002C60 RID: 11360 RVA: 0x00105D3A File Offset: 0x00103F3A
		// (set) Token: 0x06002C61 RID: 11361 RVA: 0x00105D42 File Offset: 0x00103F42
		public bool Clip
		{
			get
			{
				return this._DoClip;
			}
			set
			{
				if (value == this._DoClip)
				{
					return;
				}
				this._DoClip = value;
				if (this._GainFilter != null)
				{
					this._GainFilter.Clip = value;
				}
			}
		}

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x06002C62 RID: 11362 RVA: 0x00105D6F File Offset: 0x00103F6F
		// (set) Token: 0x06002C63 RID: 11363 RVA: 0x00105D77 File Offset: 0x00103F77
		public float ClipThreshold
		{
			get
			{
				return this._ClipThreshold;
			}
			set
			{
				if (value == this._ClipThreshold)
				{
					return;
				}
				this._ClipThreshold = value;
				if (this._GainFilter != null)
				{
					this._GainFilter.Threshold = value;
				}
			}
		}

		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x06002C64 RID: 11364 RVA: 0x00105DA4 File Offset: 0x00103FA4
		public int NbOfClippedSamples
		{
			get
			{
				if (this._GainFilter == null)
				{
					return 0;
				}
				return this._GainFilter.NbOfClippedSamples;
			}
		}

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x06002C65 RID: 11365 RVA: 0x00105DC1 File Offset: 0x00103FC1
		public GATFiltersHandler FiltersHandler
		{
			get
			{
				return this._FiltersHandler;
			}
		}

		// Token: 0x06002C66 RID: 11366 RVA: 0x00105DC9 File Offset: 0x00103FC9
		public GATTrack GetTrack(int trackIndex)
		{
			if (trackIndex >= this._tracks.Count)
			{
				return null;
			}
			return this._tracks[trackIndex];
		}

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x06002C67 RID: 11367 RVA: 0x00105DE7 File Offset: 0x00103FE7
		public int NbOfTracks
		{
			get
			{
				return this._tracks.Count;
			}
		}

		// Token: 0x06002C68 RID: 11368 RVA: 0x00105DF4 File Offset: 0x00103FF4
		public T AddTrack<T>() where T : GATTrack
		{
			T t = ScriptableObject.CreateInstance<T>();
			t.InitTrack(this, this._tracks.Count);
			this._tracks.Add(t);
			return t;
		}

		// Token: 0x06002C69 RID: 11369 RVA: 0x00105E30 File Offset: 0x00104030
		public void DeleteTrack(GATTrack track)
		{
			int num = -1;
			for (int i = 0; i < this._tracks.Count; i++)
			{
				if (track == this._tracks[i])
				{
					num = i;
					break;
				}
			}
			if (num == -1)
			{
				return;
			}
			this._tracks.RemoveAt(num);
			if (Application.isPlaying)
			{
				global::UnityEngine.Object.Destroy(track);
			}
			else
			{
				global::UnityEngine.Object.DestroyImmediate(track);
			}
			if (this._tracks.Count > num)
			{
				for (int i = num; i < this._tracks.Count; i++)
				{
					this._tracks[i].TrackNbDidChange(i);
				}
			}
		}

		// Token: 0x06002C6A RID: 11370 RVA: 0x00105ECC File Offset: 0x001040CC
		public void ClearTracks()
		{
			if (Application.isPlaying)
			{
				using (List<GATTrack>.Enumerator enumerator = this._tracks.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						GATTrack gattrack = enumerator.Current;
						global::UnityEngine.Object.Destroy(gattrack);
					}
					goto IL_006D;
				}
			}
			foreach (GATTrack gattrack2 in this._tracks)
			{
				global::UnityEngine.Object.DestroyImmediate(gattrack2);
			}
			IL_006D:
			this._tracks.Clear();
		}

		// Token: 0x06002C6B RID: 11371 RVA: 0x00105F70 File Offset: 0x00104170
		public IGATAudioThreadStream GetAudioThreadStream(int index)
		{
			return this._audioThreadStreamProxy;
		}

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x06002C6C RID: 11372 RVA: 0x0000F230 File Offset: 0x0000D430
		int IGATAudioThreadStreamOwner.NbOfStreams
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06002C6D RID: 11373 RVA: 0x00105F78 File Offset: 0x00104178
		private void Awake()
		{
			AudioSource component = base.GetComponent<AudioSource>();
			component.playOnAwake = false;
			if (component.clip != null)
			{
				component.clip = null;
			}
			if (this._FiltersHandler == null)
			{
				this.InitFilters();
			}
			if (this._tracks == null)
			{
				this._tracks = new List<GATTrack>(4);
			}
			this._scheduledSamples = new GATPlayer.SampleQueue();
			this._samplesToEnqueue = new GATPlayer.SampleQueue();
			this._discardedSamples = new GATPlayer.SampleQueue();
			this._playingSamples = new GATPlayer.PlayingSamplesQueue(this);
			this._pool = new Stack<GATPlayer.BufferedSample>(30);
			for (int i = 0; i < 30; i++)
			{
				this._pool.Push(new GATPlayer.BufferedSample());
			}
			this._audioThreadStreamProxy = new GATAudioThreadStreamProxy(GATInfo.AudioBufferSizePerChannel, GATInfo.NbOfChannels, GATAudioBuffer.AudioBufferPointer, 0, "GATPlayer " + base.gameObject.name);
		}

		// Token: 0x06002C6E RID: 11374 RVA: 0x00106057 File Offset: 0x00104257
		private void OnEnable()
		{
			if (this._pool == null)
			{
				this.Awake();
				base.GetComponent<AudioSource>().Play();
			}
		}

		// Token: 0x06002C6F RID: 11375 RVA: 0x00106072 File Offset: 0x00104272
		private void Start()
		{
			base.GetComponent<AudioSource>().Play();
		}

		// Token: 0x06002C70 RID: 11376 RVA: 0x00106080 File Offset: 0x00104280
		private void OnDisable()
		{
			if (this._playingSamples != null)
			{
				this.ClearAllQueues();
			}
			foreach (GATTrack gattrack in this._tracks)
			{
				if (gattrack != null)
				{
					gattrack.OnDisable();
				}
			}
		}

		// Token: 0x06002C71 RID: 11377 RVA: 0x001060EC File Offset: 0x001042EC
		private void OnDestroy()
		{
			if (Application.isPlaying)
			{
				foreach (GATTrack gattrack in this._tracks)
				{
					global::UnityEngine.Object.Destroy(gattrack);
				}
				global::UnityEngine.Object.Destroy(this._FiltersHandler);
				return;
			}
			foreach (GATTrack gattrack2 in this._tracks)
			{
				global::UnityEngine.Object.DestroyImmediate(gattrack2);
			}
			global::UnityEngine.Object.DestroyImmediate(this._FiltersHandler);
		}

		// Token: 0x06002C72 RID: 11378 RVA: 0x0010619C File Offset: 0x0010439C
		public static void InitStatics()
		{
			GATPlayer.BufferedSample.SharedProcessingBuffer = GATManager.GetFixedDataContainer(GATInfo.AudioBufferSizePerChannel * 2, "Player Processing Buffer");
		}

		// Token: 0x06002C73 RID: 11379 RVA: 0x001061B4 File Offset: 0x001043B4
		public static void CleanUpStatics()
		{
			GATPlayer.BufferedSample.SharedProcessingBuffer = null;
		}

		// Token: 0x06002C74 RID: 11380 RVA: 0x001061BC File Offset: 0x001043BC
		private void ClearAllQueues()
		{
			this.ClearScheduledSamples();
			GATPlayer.SampleQueue samplesToEnqueue = this._samplesToEnqueue;
			lock (samplesToEnqueue)
			{
				this._samplesToEnqueue.ReleaseAllAndPool(this);
			}
			this._playingSamples.ReleaseAllAndPool(this);
		}

		// Token: 0x06002C75 RID: 11381 RVA: 0x00106214 File Offset: 0x00104414
		private void InitFilters()
		{
			this._FiltersHandler = ScriptableObject.CreateInstance<GATFiltersHandler>();
			this._FiltersHandler.InitFiltersHandler(GATInfo.NbOfChannels);
			this._GainFilter = (GATGainFilter)this._FiltersHandler.AddFilter<GATGainFilter>(999);
			this._GainFilter.Gain = this._Gain;
			this._GainFilter.Threshold = this._ClipThreshold;
			this._GainFilter.Clip = this._DoClip;
		}

		// Token: 0x06002C76 RID: 11382 RVA: 0x0010628C File Offset: 0x0010448C
		private GATPlayer.BufferedSample GetBufferedSample()
		{
			Stack<GATPlayer.BufferedSample> pool = this._pool;
			lock (pool)
			{
				if (this._pool.Count > 0)
				{
					return this._pool.Pop();
				}
			}
			return new GATPlayer.BufferedSample();
		}

		// Token: 0x06002C77 RID: 11383 RVA: 0x001062EC File Offset: 0x001044EC
		private void PoolBufferedSample(GATPlayer.BufferedSample sample)
		{
			sample.Clear();
			Stack<GATPlayer.BufferedSample> pool = this._pool;
			lock (pool)
			{
				this._pool.Push(sample);
			}
		}

		// Token: 0x06002C78 RID: 11384 RVA: 0x00106338 File Offset: 0x00104538
		private static string GenerateLogPath()
		{
			DateTime now = DateTime.Now;
			string text = string.Format("/log-audioFilter-{0}{1:00}{2:00}-{3:00}{4:00}-{5}.txt", new object[]
			{
				now.Year,
				now.Month,
				now.Day,
				now.Hour,
				now.Minute,
				GATPlayer.LogFileCount
			});
			GATPlayer.LogFileCount++;
			string text2;
			if (!Application.isEditor)
			{
				text2 = Application.persistentDataPath + text;
			}
			else
			{
				text2 = "." + text;
			}
			return text2;
		}

		// Token: 0x06002C79 RID: 11385 RVA: 0x001063E4 File Offset: 0x001045E4
		private void OnAudioFilterRead(float[] data, int numChannels)
		{
			if (GATPlayer.WriteLog)
			{
				if (GATPlayer.streamWriter == null)
				{
					GATPlayer.streamWriterPath = GATPlayer.GenerateLogPath();
					GATPlayer.streamWriter = new StreamWriter(GATPlayer.streamWriterPath);
				}
				else if (GATPlayer.LogCheckCountdown >= 50)
				{
					if (File.Exists(GATPlayer.streamWriterPath) && new FileInfo(GATPlayer.streamWriterPath).Length > 524288000L)
					{
						GATPlayer.streamWriter.Close();
						GATPlayer.oldLogs.Add(GATPlayer.streamWriterPath);
						GATPlayer.streamWriterPath = GATPlayer.GenerateLogPath();
						GATPlayer.streamWriter = new StreamWriter(GATPlayer.streamWriterPath);
						if (GATPlayer.oldLogs.Count > 5)
						{
							File.Delete(GATPlayer.oldLogs[0]);
							GATPlayer.oldLogs.RemoveAt(0);
						}
					}
				}
				else
				{
					GATPlayer.LogCheckCountdown++;
				}
			}
			int num = data.Length;
			StreamWriter streamWriter = GATPlayer.streamWriter;
			if (streamWriter != null)
			{
				streamWriter.WriteLine(string.Format("\nOnAudioFilterRead: {0} samples, {1} channels.", num, numChannels));
			}
			bool flag = false;
			GATPlayer.BufferedSample bufferedSample = this._scheduledSamples.head.next;
			GATPlayer.SampleQueue sampleQueue;
			if (bufferedSample != null)
			{
				double num2 = AudioSettings.dspTime + GATInfo.AudioBufferDuration;
				while (bufferedSample != null)
				{
					if (num2 > bufferedSample.scheduledDspTime)
					{
						bufferedSample.shouldBeRemoved = true;
						flag = true;
						bufferedSample.OffsetInBuffer = (int)((bufferedSample.scheduledDspTime - AudioSettings.dspTime) * (double)GATInfo.OutputSampleRate);
						StreamWriter streamWriter2 = GATPlayer.streamWriter;
						if (streamWriter2 != null)
						{
							streamWriter2.WriteLine(string.Format("\tstarting sample {0} ({1}) at offset {2} ({3} > {4})", new object[]
							{
								bufferedSample.Id,
								bufferedSample.AudioData.SampleName,
								bufferedSample.OffsetInBuffer,
								num2,
								bufferedSample.scheduledDspTime
							}));
						}
					}
					else
					{
						StreamWriter streamWriter3 = GATPlayer.streamWriter;
						if (streamWriter3 != null)
						{
							streamWriter3.WriteLine(string.Format("\tnot starting sample {0} ({1}) ({2} <= {3})", new object[]
							{
								bufferedSample.Id,
								bufferedSample.AudioData.SampleName,
								num2,
								bufferedSample.scheduledDspTime
							}));
						}
					}
					bufferedSample = bufferedSample.next;
				}
				if (flag)
				{
					sampleQueue = this._scheduledSamples;
					lock (sampleQueue)
					{
						this._scheduledSamples.TrimAndKeepDiscarded(this._discardedSamples);
					}
					this._playingSamples.Enqueue(this._discardedSamples);
				}
			}
			sampleQueue = this._samplesToEnqueue;
			lock (sampleQueue)
			{
				if (this._samplesToEnqueue.head.next != null)
				{
					this._playingSamples.Enqueue(this._samplesToEnqueue);
					this._samplesToEnqueue.Clear();
				}
			}
			bufferedSample = this._playingSamples.head.next;
			if (this.onPlayerWillMix != null)
			{
				this.onPlayerWillMix();
			}
			if (bufferedSample == null)
			{
				bool flag3 = true;
				for (int i = 0; i < this._tracks.Count; i++)
				{
					if (this._tracks[i] != null && this._tracks[i].FXAndMixTo(data))
					{
						flag3 = false;
					}
				}
				if (this._FiltersHandler.HasFilters && this._FiltersHandler.ApplyFilters(data, 0, num, flag3))
				{
					flag3 = false;
				}
				this._audioThreadStreamProxy.BroadcastStream(data, 0, flag3);
				if (this.onPlayerDidMix != null)
				{
					this.onPlayerDidMix();
				}
				return;
			}
			flag = false;
			while (bufferedSample != null)
			{
				if (bufferedSample.MixNow(data))
				{
					flag = true;
				}
				bufferedSample = bufferedSample.next;
			}
			if (flag)
			{
				this._playingSamples.TrimAndReleaseDiscarded();
			}
			for (int i = 0; i < this._tracks.Count; i++)
			{
				if (this._tracks[i] != null)
				{
					this._tracks[i].FXAndMixTo(data);
				}
			}
			if (this._FiltersHandler.HasFilters)
			{
				this._FiltersHandler.ApplyFilters(data, 0, num, false);
			}
			this._audioThreadStreamProxy.BroadcastStream(data, 0, false);
			if (this.onPlayerDidMix != null)
			{
				this.onPlayerDidMix();
			}
			if (this._releasePlaying)
			{
				this._playingSamples.ReleaseAllAndPool(this);
				this._releasePlaying = false;
				float num3 = 1f / (float)(data.Length / numChannels);
				float num4 = 1f;
				for (int i = 0; i < data.Length; i += numChannels)
				{
					data[i] *= num4;
					if (i + 1 < data.Length)
					{
						data[i + 1] *= num4;
					}
					num4 -= num3;
				}
			}
			if (this._release && !this._releasePlaying)
			{
				for (int i = 0; i < data.Length; i++)
				{
					data[i] = 0f;
				}
			}
		}

		// Token: 0x04001DF4 RID: 7668
		public GATPlayer.OnPlayerAction onPlayerWillMix;

		// Token: 0x04001DF5 RID: 7669
		public GATPlayer.OnPlayerAction onPlayerDidMix;

		// Token: 0x04001DF6 RID: 7670
		private GATPlayer.SampleQueue _scheduledSamples;

		// Token: 0x04001DF7 RID: 7671
		private GATPlayer.SampleQueue _samplesToEnqueue;

		// Token: 0x04001DF8 RID: 7672
		private GATPlayer.SampleQueue _discardedSamples;

		// Token: 0x04001DF9 RID: 7673
		private GATPlayer.PlayingSamplesQueue _playingSamples;

		// Token: 0x04001DFA RID: 7674
		private Stack<GATPlayer.BufferedSample> _pool;

		// Token: 0x04001DFB RID: 7675
		private GATAudioThreadStreamProxy _audioThreadStreamProxy;

		// Token: 0x04001DFC RID: 7676
		private volatile bool _releasePlaying;

		// Token: 0x04001DFD RID: 7677
		private volatile bool _release;

		// Token: 0x04001DFE RID: 7678
		[SerializeField]
		private List<GATTrack> _tracks = new List<GATTrack>(4);

		// Token: 0x04001DFF RID: 7679
		[SerializeField]
		private GATFiltersHandler _FiltersHandler;

		// Token: 0x04001E00 RID: 7680
		[SerializeField]
		private GATGainFilter _GainFilter;

		// Token: 0x04001E01 RID: 7681
		[SerializeField]
		private float _Gain = 1f;

		// Token: 0x04001E02 RID: 7682
		[SerializeField]
		private bool _DoClip = true;

		// Token: 0x04001E03 RID: 7683
		[SerializeField]
		private float _ClipThreshold = 1f;

		// Token: 0x04001E04 RID: 7684
		private static List<string> oldLogs = new List<string>();

		// Token: 0x04001E05 RID: 7685
		private static string streamWriterPath;

		// Token: 0x04001E06 RID: 7686
		public static StreamWriter streamWriter = null;

		// Token: 0x04001E07 RID: 7687
		private static bool WriteLog = false;

		// Token: 0x04001E08 RID: 7688
		private static int LogFileCount = 0;

		// Token: 0x04001E09 RID: 7689
		private static int LogCheckCountdown = 0;

		// Token: 0x02000457 RID: 1111
		// (Invoke) Token: 0x06002C7D RID: 11389
		public delegate bool OnShouldMixSample(IGATBufferedSample bufferedSample, int length, float[] audioBuffer);

		// Token: 0x02000458 RID: 1112
		// (Invoke) Token: 0x06002C81 RID: 11393
		public delegate void OnPlayerAction();

		// Token: 0x02000459 RID: 1113
		private class BufferedSample : IGATBufferedSample, IGATBufferedSampleOptions
		{
			// Token: 0x17000ACD RID: 2765
			// (get) Token: 0x06002C84 RID: 11396 RVA: 0x001068ED File Offset: 0x00104AED
			// (set) Token: 0x06002C85 RID: 11397 RVA: 0x001068F5 File Offset: 0x00104AF5
			public int Id { get; private set; }

			// Token: 0x17000ACE RID: 2766
			// (get) Token: 0x06002C86 RID: 11398 RVA: 0x001068FE File Offset: 0x00104AFE
			// (set) Token: 0x06002C87 RID: 11399 RVA: 0x00106906 File Offset: 0x00104B06
			public bool IsFirstChunk { get; set; }

			// Token: 0x17000ACF RID: 2767
			// (get) Token: 0x06002C88 RID: 11400 RVA: 0x0010690F File Offset: 0x00104B0F
			// (set) Token: 0x06002C89 RID: 11401 RVA: 0x00106917 File Offset: 0x00104B17
			public bool IsLastChunk { get; set; }

			// Token: 0x17000AD0 RID: 2768
			// (get) Token: 0x06002C8A RID: 11402 RVA: 0x00106920 File Offset: 0x00104B20
			// (set) Token: 0x06002C8B RID: 11403 RVA: 0x00106928 File Offset: 0x00104B28
			public AGATPanInfo PanInfo { get; private set; }

			// Token: 0x17000AD1 RID: 2769
			// (get) Token: 0x06002C8C RID: 11404 RVA: 0x00106931 File Offset: 0x00104B31
			// (set) Token: 0x06002C8D RID: 11405 RVA: 0x00106939 File Offset: 0x00104B39
			public GATData AudioData { get; private set; }

			// Token: 0x17000AD2 RID: 2770
			// (get) Token: 0x06002C8E RID: 11406 RVA: 0x00106942 File Offset: 0x00104B42
			// (set) Token: 0x06002C8F RID: 11407 RVA: 0x0010694A File Offset: 0x00104B4A
			public int OffsetInBuffer { get; set; }

			// Token: 0x17000AD3 RID: 2771
			// (get) Token: 0x06002C90 RID: 11408 RVA: 0x00106953 File Offset: 0x00104B53
			// (set) Token: 0x06002C91 RID: 11409 RVA: 0x0010695B File Offset: 0x00104B5B
			public int NextIndex { get; set; }

			// Token: 0x17000AD4 RID: 2772
			// (get) Token: 0x06002C92 RID: 11410 RVA: 0x00106964 File Offset: 0x00104B64
			public GATData ProcessingBuffer
			{
				get
				{
					return GATPlayer.BufferedSample.__processingBuffer;
				}
			}

			// Token: 0x17000AD5 RID: 2773
			// (get) Token: 0x06002C93 RID: 11411 RVA: 0x0010696B File Offset: 0x00104B6B
			public GATTrack Track
			{
				get
				{
					return this._track;
				}
			}

			// Token: 0x17000AD6 RID: 2774
			// (get) Token: 0x06002C94 RID: 11412 RVA: 0x00106973 File Offset: 0x00104B73
			public float PlayingGain
			{
				get
				{
					return this._gain;
				}
			}

			// Token: 0x06002C95 RID: 11413 RVA: 0x0010697B File Offset: 0x00104B7B
			public void CacheToProcessingBuffer(int length)
			{
				this.AudioData.CopyTo(GATPlayer.BufferedSample.__processingBuffer, 0, this.NextIndex, length);
			}

			// Token: 0x06002C96 RID: 11414 RVA: 0x00106995 File Offset: 0x00104B95
			public void SetEnd(int numSamples, int fadeLength)
			{
				this._count = numSamples;
				this._fadeStart = numSamples - fadeLength;
				this._fadeSamples = fadeLength;
			}

			// Token: 0x17000AD7 RID: 2775
			// (get) Token: 0x06002C97 RID: 11415 RVA: 0x00106964 File Offset: 0x00104B64
			// (set) Token: 0x06002C98 RID: 11416 RVA: 0x001069AE File Offset: 0x00104BAE
			public static GATData SharedProcessingBuffer
			{
				get
				{
					return GATPlayer.BufferedSample.__processingBuffer;
				}
				set
				{
					GATPlayer.BufferedSample.__processingBuffer = value;
				}
			}

			// Token: 0x06002C99 RID: 11417 RVA: 0x001069B6 File Offset: 0x00104BB6
			public BufferedSample()
			{
				this.Id = GATPlayer.BufferedSample.nextId;
				GATPlayer.BufferedSample.nextId++;
			}

			// Token: 0x06002C9A RID: 11418 RVA: 0x001069D5 File Offset: 0x00104BD5
			public void Init(GATData isample, AGATPanInfo panInfo, GATPlayer.OnShouldMixSample callback, float gain = 1f)
			{
				this.AudioData = isample;
				this.PanInfo = panInfo;
				this._onShouldMixSample = callback;
				this._gain = gain;
				this.IsFirstChunk = true;
				this._count = isample.Count;
				this._fadeStart = -1;
			}

			// Token: 0x06002C9B RID: 11419 RVA: 0x00106A0E File Offset: 0x00104C0E
			public void Init(GATData isample, GATTrack track, GATPlayer.OnShouldMixSample callback, float gain = 1f)
			{
				this.AudioData = isample;
				this._track = track;
				this._onShouldMixSample = callback;
				this._gain = gain;
				this.IsFirstChunk = true;
				this._count = isample.Count;
				this._fadeStart = -1;
			}

			// Token: 0x06002C9C RID: 11420 RVA: 0x00106A48 File Offset: 0x00104C48
			public void Clear()
			{
				this.AudioData.Release();
				this._onShouldMixSample = null;
				this.IsLastChunk = false;
				this.next = null;
				this.AudioData = null;
				this.shouldBeRemoved = false;
				this.PanInfo = null;
				this.NextIndex = 0;
				this._track = null;
			}

			// Token: 0x06002C9D RID: 11421 RVA: 0x00106A98 File Offset: 0x00104C98
			public bool MixNow(float[] audioBuffer)
			{
				StreamWriter streamWriter = GATPlayer.streamWriter;
				if (streamWriter != null)
				{
					streamWriter.WriteLine(string.Format("\tmixing {0} ({1}) ...", this.Id, this.AudioData.SampleName));
				}
				int num = GATInfo.AudioBufferSizePerChannel - this.OffsetInBuffer;
				bool flag = true;
				if (num > this._count - this.NextIndex)
				{
					num = this._count - this.NextIndex;
					this.IsLastChunk = true;
				}
				if (this._onShouldMixSample != null)
				{
					flag = this._onShouldMixSample(this, num, audioBuffer);
				}
				if (flag)
				{
					if (this._fadeStart > -1 && this.NextIndex + num > this._fadeStart)
					{
						int num2 = num;
						this.CacheToProcessingBuffer(num);
						if (this.NextIndex < this._fadeStart)
						{
							num2 = this.NextIndex + num - this._fadeStart;
							float num3 = this._gain;
							float num4 = Mathf.Lerp(this._gain, 0f, (float)num2 / (float)this._fadeSamples);
							int num5 = this._fadeStart - this.NextIndex;
							GATPlayer.BufferedSample.__processingBuffer.Gain(0, num5, this._gain);
							GATPlayer.BufferedSample.__processingBuffer.SmoothedGain(num5, num2, num3, num4);
						}
						else
						{
							int num6 = this.NextIndex - this._fadeStart;
							float num3 = Mathf.Lerp(this._gain, 0f, (float)num6 / (float)this._fadeSamples);
							float num4 = Mathf.Lerp(this._gain, 0f, (float)(num6 + num2) / (float)this._fadeSamples);
							GATPlayer.BufferedSample.__processingBuffer.SmoothedGain(0, num2, num3, num4);
						}
						if (this._track != null)
						{
							this._track.MixFrom(GATPlayer.BufferedSample.__processingBuffer, 0, this.OffsetInBuffer, num, 1f);
						}
						else
						{
							this.PanInfo.PanMixProcessingBuffer(this, num, audioBuffer, 1f);
						}
					}
					else if (this._track != null)
					{
						this._track.MixFrom(this.AudioData, this.NextIndex, this.OffsetInBuffer, num, this._gain);
					}
					else
					{
						this.PanInfo.PanMixSample(this, num, audioBuffer, this._gain);
					}
					this.NextIndex += num;
				}
				if (this.IsFirstChunk)
				{
					this.IsFirstChunk = false;
					this.OffsetInBuffer = 0;
				}
				if (this.IsLastChunk)
				{
					this.shouldBeRemoved = true;
				}
				return this.shouldBeRemoved;
			}

			// Token: 0x04001E11 RID: 7697
			private static GATData __processingBuffer;

			// Token: 0x04001E12 RID: 7698
			public GATPlayer.BufferedSample next;

			// Token: 0x04001E13 RID: 7699
			public bool shouldBeRemoved;

			// Token: 0x04001E14 RID: 7700
			public double scheduledDspTime;

			// Token: 0x04001E15 RID: 7701
			private GATPlayer.OnShouldMixSample _onShouldMixSample;

			// Token: 0x04001E16 RID: 7702
			private float _gain;

			// Token: 0x04001E17 RID: 7703
			private GATTrack _track;

			// Token: 0x04001E18 RID: 7704
			private int _count;

			// Token: 0x04001E19 RID: 7705
			private int _fadeStart;

			// Token: 0x04001E1A RID: 7706
			private int _fadeSamples;

			// Token: 0x04001E1B RID: 7707
			private static int nextId = 1;

			// Token: 0x04001E1C RID: 7708
			public static GATPlayer.BufferedSample.VoidSampleOptions VoidOptions = new GATPlayer.BufferedSample.VoidSampleOptions();

			// Token: 0x0200045A RID: 1114
			public class VoidSampleOptions : IGATBufferedSampleOptions
			{
				// Token: 0x06002C9F RID: 11423 RVA: 0x00004B87 File Offset: 0x00002D87
				public void SetEnd(int numSamples, int fadeLength)
				{
				}
			}
		}

		// Token: 0x0200045B RID: 1115
		private class LinkedHead<T>
		{
			// Token: 0x04001E1D RID: 7709
			public T next;
		}

		// Token: 0x0200045C RID: 1116
		private class SampleQueue
		{
			// Token: 0x06002CA2 RID: 11426 RVA: 0x00106CE5 File Offset: 0x00104EE5
			public SampleQueue()
			{
				this.head = new GATPlayer.LinkedHead<GATPlayer.BufferedSample>();
			}

			// Token: 0x06002CA3 RID: 11427 RVA: 0x00106CF8 File Offset: 0x00104EF8
			public void Clear()
			{
				this.head.next = null;
				this.last = null;
			}

			// Token: 0x06002CA4 RID: 11428 RVA: 0x00106D10 File Offset: 0x00104F10
			public void ReleaseAllAndPool(GATPlayer parentPlayer)
			{
				while (this.head.next != null)
				{
					parentPlayer.PoolBufferedSample(this.head.next);
					this.head.next = this.head.next.next;
				}
				this.Clear();
			}

			// Token: 0x06002CA5 RID: 11429 RVA: 0x00106D60 File Offset: 0x00104F60
			public void Enqueue(GATPlayer.SampleQueue queue)
			{
				if (queue.last != null)
				{
					queue.last.next = this.head.next;
					this.head.next = queue.head.next;
					if (this.last == null)
					{
						this.last = queue.last;
					}
				}
			}

			// Token: 0x06002CA6 RID: 11430 RVA: 0x00106DB5 File Offset: 0x00104FB5
			public void Enqueue(GATPlayer.BufferedSample sample)
			{
				if (this.last == null)
				{
					this.last = sample;
					this.last.next = null;
				}
				sample.next = this.head.next;
				this.head.next = sample;
			}

			// Token: 0x06002CA7 RID: 11431 RVA: 0x00106DF0 File Offset: 0x00104FF0
			public void TrimAndKeepDiscarded(GATPlayer.SampleQueue refQueue)
			{
				GATPlayer.BufferedSample bufferedSample = null;
				refQueue.Clear();
				while (this.head.next != null && this.head.next.shouldBeRemoved)
				{
					GATPlayer.BufferedSample bufferedSample2 = this.head.next;
					bufferedSample2.shouldBeRemoved = false;
					this.head.next = bufferedSample2.next;
					refQueue.Enqueue(bufferedSample2);
				}
				if (this.head.next != null)
				{
					bufferedSample = this.head.next;
					while (bufferedSample.next != null)
					{
						if (bufferedSample.next.shouldBeRemoved)
						{
							GATPlayer.BufferedSample bufferedSample2 = bufferedSample.next;
							bufferedSample2.shouldBeRemoved = false;
							bufferedSample.next = bufferedSample2.next;
							refQueue.Enqueue(bufferedSample2);
						}
						else
						{
							bufferedSample = bufferedSample.next;
						}
					}
				}
				if (this.head.next == null)
				{
					this.last = null;
					return;
				}
				this.last = bufferedSample;
			}

			// Token: 0x04001E1E RID: 7710
			public GATPlayer.LinkedHead<GATPlayer.BufferedSample> head;

			// Token: 0x04001E1F RID: 7711
			public GATPlayer.BufferedSample last;
		}

		// Token: 0x0200045D RID: 1117
		private class PlayingSamplesQueue : GATPlayer.SampleQueue
		{
			// Token: 0x06002CA8 RID: 11432 RVA: 0x00106EC7 File Offset: 0x001050C7
			public PlayingSamplesQueue(GATPlayer parentPlayer)
			{
				this._parentPlayer = parentPlayer;
			}

			// Token: 0x06002CA9 RID: 11433 RVA: 0x00106ED8 File Offset: 0x001050D8
			public void TrimAndReleaseDiscarded()
			{
				GATPlayer.BufferedSample bufferedSample = null;
				while (this.head.next != null && this.head.next.shouldBeRemoved)
				{
					GATPlayer.BufferedSample bufferedSample2 = this.head.next;
					this.head.next = bufferedSample2.next;
					this._parentPlayer.PoolBufferedSample(bufferedSample2);
				}
				if (this.head.next != null)
				{
					bufferedSample = this.head.next;
					while (bufferedSample.next != null)
					{
						if (bufferedSample.next.shouldBeRemoved)
						{
							GATPlayer.BufferedSample bufferedSample2 = bufferedSample.next;
							bufferedSample.next = bufferedSample2.next;
							this._parentPlayer.PoolBufferedSample(bufferedSample2);
						}
						else
						{
							bufferedSample = bufferedSample.next;
						}
					}
				}
				if (this.head.next == null)
				{
					this.last = null;
					return;
				}
				this.last = bufferedSample;
			}

			// Token: 0x04001E20 RID: 7712
			private GATPlayer _parentPlayer;
		}
	}
}
