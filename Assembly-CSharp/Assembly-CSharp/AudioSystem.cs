using System;
using System.Collections.Generic;
using GAudio;
using Metro;
using UnityEngine;

// Token: 0x020000ED RID: 237
public class AudioSystem : IGATPulseClient
{
	// Token: 0x14000007 RID: 7
	// (add) Token: 0x06000853 RID: 2131 RVA: 0x000320EC File Offset: 0x000302EC
	// (remove) Token: 0x06000854 RID: 2132 RVA: 0x00032124 File Offset: 0x00030324
	public event AudioSystem.SignalPulseDelegate SignalPulse;

	// Token: 0x06000855 RID: 2133 RVA: 0x0003215C File Offset: 0x0003035C
	public bool Start(bool isAudioRunning)
	{
		this.m_isRunning = true;
		global::Metro.Debug.Log("AudioSystem: Starting. Sample rate: {0} kHz.", new object[] { AudioSettings.outputSampleRate });
		this.audioDatabase = new AudioDatabase();
		if (isAudioRunning && !this.audioDatabase.LoadBanks())
		{
			global::Metro.Debug.Log("AudioSystem: Failed to load sample banks, disabling audio.");
			isAudioRunning = false;
			if (!Main.IsMobile && !Main.IsDemo)
			{
				NotificationSystem.Instance.AddNotification(LocaleDatabase.Instance.CurrentLocale.GetString(StringId.SAMPLE_RATE_MESSAGE), NotificationSystem.Position.BOTTOM_LEFT, null);
			}
		}
		if (isAudioRunning)
		{
			this.audioDatabase.LoadLoadouts();
			this.masterPulse = this.audioDatabase.MasterPulse;
			this.staticPulse = this.audioDatabase.StaticPulse;
			if (this.masterPulse != null)
			{
				this.defaultPulsePeriod = this.masterPulse.Period;
				MasterPulseModule masterPulseModule = this.masterPulse;
				masterPulseModule.onWillPulse = (PulseModule.OnPulseHandler)Delegate.Combine(masterPulseModule.onWillPulse, new PulseModule.OnPulseHandler(this.OnWillPulse));
				this.masterPulse.SubscribeToPulse(this);
				this.pulseLatency = (float)GATManager.UniqueInstance.PulseLatency * 1.5f;
			}
			else
			{
				global::UnityEngine.Debug.Log("AudioSystem: Failed to subscribe to master pulse.");
			}
		}
		else
		{
			this.pulseLatency = 0.15f;
		}
		return true;
	}

	// Token: 0x06000856 RID: 2134 RVA: 0x000322A0 File Offset: 0x000304A0
	public void Stop()
	{
		GATPlayer defaultPlayer = GATManager.DefaultPlayer;
		if (defaultPlayer != null)
		{
			defaultPlayer.Stop();
		}
	}

	// Token: 0x06000857 RID: 2135 RVA: 0x000322C4 File Offset: 0x000304C4
	public void Update(float elapsedTime)
	{
		if (this.masterPulse != null)
		{
			if (this.lastDspTime == this.DspTime)
			{
				this.pausedDspFrameCount++;
				if (this.pausedDspFrameCount >= 90)
				{
					global::Metro.Debug.Log("AudioSystem: Audio thread halted, faking DSP clock from now on.");
					MasterPulseModule masterPulseModule = this.masterPulse;
					masterPulseModule.onWillPulse = (PulseModule.OnPulseHandler)Delegate.Remove(masterPulseModule.onWillPulse, new PulseModule.OnPulseHandler(this.OnWillPulse));
					this.masterPulse.UnsubscribeToPulse(this);
					this.masterPulse = null;
					this.fakeDspTime = this.lastDspTime;
				}
			}
			else
			{
				this.pausedDspFrameCount = 0;
			}
			this.lastDspTime = this.DspTime;
		}
		if (this.masterPulse == null)
		{
			this.fakeDspTime += (double)elapsedTime;
			while (this.fakeDspTime >= this.nextFakePulse - 0.10000000149011612)
			{
				if (this.SignalPulse != null)
				{
					this.SignalPulse(this.nextFakePulse, this.fakePulseCount % 12, this.fakePulseCount);
				}
				this.nextFakePulse += 0.8333333134651184 / (double)this.pulseTimeScale.Scale;
				this.fakePulseCount++;
			}
		}
		double num = this.DspTime - 1.0;
		int num2 = 0;
		while (num2 < this.events.Count && this.events[num2].DspTime < num)
		{
			num2++;
		}
		if (num2 > 0)
		{
			this.events.RemoveRange(0, num2);
		}
		int i = 0;
		while (i < this.playingSamples.Count)
		{
			AudioSample audioSample = this.playingSamples[i];
			if (audioSample.CanRecycle)
			{
				audioSample.Recycle();
				this.playingSamples.RemoveAt(i);
				this.freeSamples.Add(audioSample);
			}
			else
			{
				i++;
			}
		}
		StationAdded.CullVoices();
	}

	// Token: 0x06000858 RID: 2136 RVA: 0x0003249C File Offset: 0x0003069C
	public void UpdateVolume()
	{
		GATPlayer defaultPlayer = GATManager.DefaultPlayer;
		if (defaultPlayer != null)
		{
			float num;
			switch (Profile.Instance.Volume)
			{
			case 0:
				num = 0.25f;
				break;
			case 1:
				num = 0.5f;
				break;
			case 2:
				num = 1f;
				break;
			case 3:
				num = 0f;
				break;
			default:
				num = 1f;
				break;
			}
			if (Main.Instance.SubscriptionPlatform.HasFocus)
			{
				num = 0f;
			}
			defaultPlayer.Gain = num;
		}
	}

	// Token: 0x06000859 RID: 2137 RVA: 0x00032528 File Offset: 0x00030728
	public AudioSample GetSample(IGATDataOwner sampleData)
	{
		AudioSample audioSample;
		if (this.freeSamples.Count > 0)
		{
			audioSample = this.freeSamples[this.freeSamples.Count - 1];
			this.freeSamples.RemoveAt(this.freeSamples.Count - 1);
		}
		else
		{
			audioSample = new AudioSample();
		}
		audioSample.Initialise(sampleData);
		this.playingSamples.Add(audioSample);
		return audioSample;
	}

	// Token: 0x0600085A RID: 2138 RVA: 0x00032594 File Offset: 0x00030794
	public void ScheduleEvent(AudioEvent audioEvent)
	{
		if (audioEvent == null)
		{
			return;
		}
		this.events.Add(audioEvent);
		int count = this.audioEventListeners.Count;
		for (int i = 0; i < count; i++)
		{
			AudioSystem.AudioEventListener audioEventListener = this.audioEventListeners[i];
			if (audioEventListener.filter.IsEventFiltered(audioEvent))
			{
				audioEventListener.signal(audioEvent);
			}
		}
	}

	// Token: 0x0600085B RID: 2139 RVA: 0x000325F1 File Offset: 0x000307F1
	public int AddAudioEventListener(AudioSystem.SignalAudioEventScheduled signal, AudioEventFilter filter)
	{
		this.audioEventListeners.Add(new AudioSystem.AudioEventListener(signal, filter));
		return this.audioEventListeners[this.audioEventListeners.Count - 1].id;
	}

	// Token: 0x0600085C RID: 2140 RVA: 0x00032624 File Offset: 0x00030824
	public void RemoveAudioEventListener(int listenerId)
	{
		for (int i = 0; i < this.audioEventListeners.Count; i++)
		{
			if (this.audioEventListeners[i].id == listenerId)
			{
				this.audioEventListeners.RemoveAt(i);
				return;
			}
		}
	}

	// Token: 0x170001D1 RID: 465
	// (get) Token: 0x0600085D RID: 2141 RVA: 0x00032668 File Offset: 0x00030868
	public float PulseLatency
	{
		get
		{
			return this.pulseLatency;
		}
	}

	// Token: 0x0600085E RID: 2142 RVA: 0x00032670 File Offset: 0x00030870
	public List<AudioEvent> GetEvents(double fromDspTime, int minId, AudioEventFilter filter, City city = null)
	{
		this.queriedEvents.Clear();
		int i;
		for (i = 0; i < this.events.Count; i++)
		{
			if (this.events[i].Id >= minId)
			{
				break;
			}
		}
		while (i < this.events.Count)
		{
			if (filter.IsEventFiltered(this.events[i]))
			{
				City city2 = this.events[i].City;
				if (city2 == null || city == null || city2 == city)
				{
					this.queriedEvents.Add(this.events[i]);
				}
			}
			i++;
		}
		return this.queriedEvents;
	}

	// Token: 0x170001D2 RID: 466
	// (get) Token: 0x0600085F RID: 2143 RVA: 0x00032716 File Offset: 0x00030916
	// (set) Token: 0x06000860 RID: 2144 RVA: 0x00032720 File Offset: 0x00030920
	public TimeScale ScheduledPulseTimeScale
	{
		get
		{
			return this.pulseTimeScale;
		}
		set
		{
			if (this.pulseTimeScale == value)
			{
				return;
			}
			this.pulseTimeScale = value;
			if (this.masterPulse != null)
			{
				this.masterPulse.NewPeriod = this.defaultPulsePeriod / (double)this.pulseTimeScale.Scale;
				if (value == TimeScale.Double)
				{
					this.staticPulse.NewPeriod = this.defaultPulsePeriod / (double)TimeScale.Single.Scale;
					return;
				}
				this.staticPulse.NewPeriod = this.defaultPulsePeriod / (double)this.pulseTimeScale.Scale;
			}
		}
	}

	// Token: 0x170001D3 RID: 467
	// (get) Token: 0x06000861 RID: 2145 RVA: 0x000327AE File Offset: 0x000309AE
	public TimeScale ActivePulseTimeScale
	{
		get
		{
			if (this.masterPulse == null)
			{
				return this.pulseTimeScale;
			}
			return TimeScale.FromScale((float)(this.defaultPulsePeriod / this.masterPulse.Period));
		}
	}

	// Token: 0x170001D4 RID: 468
	// (get) Token: 0x06000862 RID: 2146 RVA: 0x000327DD File Offset: 0x000309DD
	public double PulsePeriod
	{
		get
		{
			if (this.masterPulse == null)
			{
				return 0.8333333134651184 / (double)this.pulseTimeScale.Scale;
			}
			return this.masterPulse.Period;
		}
	}

	// Token: 0x06000863 RID: 2147 RVA: 0x0003280F File Offset: 0x00030A0F
	public void OnWillPulse(IGATPulseInfo pulseInfo)
	{
		this.ScheduleEvent(AudioEvent.CreateEvent(pulseInfo.PulseDspTime, AudioEventType.Pulse, null, 0.5f, 1f, null, -1f));
	}

	// Token: 0x06000864 RID: 2148 RVA: 0x0003283C File Offset: 0x00030A3C
	public void OnPulse(IGATPulseInfo pulseInfo)
	{
		if (pulseInfo.StepIndex == 0)
		{
			this.pulseLoopCount++;
		}
		if (this.SignalPulse != null)
		{
			this.SignalPulse(pulseInfo.PulseDspTime, pulseInfo.StepIndex, this.pulseLoopCount * this.Database.MasterPulse.Steps.Length + pulseInfo.StepIndex);
		}
		this.fakePulseCount = pulseInfo.StepIndex;
		this.nextFakePulse = pulseInfo.PulseDspTime + 0.8333333134651184 / (double)this.pulseTimeScale.Scale;
	}

	// Token: 0x06000865 RID: 2149 RVA: 0x00004B87 File Offset: 0x00002D87
	public void PulseStepsDidChange(bool[] newSteps)
	{
	}

	// Token: 0x170001D5 RID: 469
	// (get) Token: 0x06000866 RID: 2150 RVA: 0x000328CD File Offset: 0x00030ACD
	public double DspTime
	{
		get
		{
			if (!(this.masterPulse != null))
			{
				return this.fakeDspTime;
			}
			return AudioSettings.dspTime;
		}
	}

	// Token: 0x170001D6 RID: 470
	// (get) Token: 0x06000867 RID: 2151 RVA: 0x000328E9 File Offset: 0x00030AE9
	public AudioDatabase Database
	{
		get
		{
			return this.audioDatabase;
		}
	}

	// Token: 0x170001D7 RID: 471
	// (get) Token: 0x06000868 RID: 2152 RVA: 0x000328F1 File Offset: 0x00030AF1
	public static AudioSystem Instance
	{
		get
		{
			if (AudioSystem.instance == null)
			{
				AudioSystem.instance = new AudioSystem();
			}
			return AudioSystem.instance;
		}
	}

	// Token: 0x170001D8 RID: 472
	// (get) Token: 0x06000869 RID: 2153 RVA: 0x00032909 File Offset: 0x00030B09
	public bool IsRunning
	{
		get
		{
			return this.m_isRunning;
		}
	}

	// Token: 0x0600086A RID: 2154 RVA: 0x00032914 File Offset: 0x00030B14
	private AudioSystem()
	{
	}

	// Token: 0x040004EA RID: 1258
	private AudioDatabase audioDatabase;

	// Token: 0x040004EB RID: 1259
	private bool m_isRunning;

	// Token: 0x040004EC RID: 1260
	private MasterPulseModule masterPulse;

	// Token: 0x040004ED RID: 1261
	private MasterPulseModule staticPulse;

	// Token: 0x040004EE RID: 1262
	private double defaultPulsePeriod;

	// Token: 0x040004EF RID: 1263
	private int pulseLoopCount;

	// Token: 0x040004F0 RID: 1264
	private TimeScale pulseTimeScale = TimeScale.Single;

	// Token: 0x040004F1 RID: 1265
	private int pauseIndex;

	// Token: 0x040004F2 RID: 1266
	private double pauseOffset;

	// Token: 0x040004F3 RID: 1267
	private List<AudioEvent> queriedEvents = new List<AudioEvent>();

	// Token: 0x040004F4 RID: 1268
	private List<AudioEvent> events = new List<AudioEvent>();

	// Token: 0x040004F5 RID: 1269
	private List<AudioSample> playingSamples = new List<AudioSample>(200);

	// Token: 0x040004F6 RID: 1270
	private List<AudioSample> freeSamples = new List<AudioSample>(200);

	// Token: 0x040004F7 RID: 1271
	private float pulseLatency;

	// Token: 0x040004F8 RID: 1272
	private double lastDspTime;

	// Token: 0x040004F9 RID: 1273
	private int pausedDspFrameCount;

	// Token: 0x040004FA RID: 1274
	private double nextFakePulse = 0.8333333134651184;

	// Token: 0x040004FB RID: 1275
	private double fakeDspTime;

	// Token: 0x040004FC RID: 1276
	private int fakePulseCount;

	// Token: 0x040004FD RID: 1277
	private const double FAKE_PULSE_LATENCY = 0.10000000149011612;

	// Token: 0x040004FE RID: 1278
	private const double FAKE_PULSE_PERIOD = 0.8333333134651184;

	// Token: 0x040004FF RID: 1279
	private const int SkippedDspFrameThreshold = 90;

	// Token: 0x04000501 RID: 1281
	private List<AudioSystem.AudioEventListener> audioEventListeners = new List<AudioSystem.AudioEventListener>();

	// Token: 0x04000502 RID: 1282
	private static AudioSystem instance;

	// Token: 0x020000EE RID: 238
	// (Invoke) Token: 0x0600086C RID: 2156
	public delegate void SignalPulseDelegate(double pulseTime, int pulseIndex, int pulseLoopCount);

	// Token: 0x020000EF RID: 239
	// (Invoke) Token: 0x06000870 RID: 2160
	public delegate void SignalAudioEventScheduled(AudioEvent scheduledAudioEvent);

	// Token: 0x020000F0 RID: 240
	private struct AudioEventListener
	{
		// Token: 0x06000873 RID: 2163 RVA: 0x00032982 File Offset: 0x00030B82
		public AudioEventListener(AudioSystem.SignalAudioEventScheduled signal, AudioEventFilter filter)
		{
			this.id = AudioSystem.AudioEventListener.nextId++;
			this.signal = signal;
			this.filter = filter;
		}

		// Token: 0x04000503 RID: 1283
		public int id;

		// Token: 0x04000504 RID: 1284
		public AudioSystem.SignalAudioEventScheduled signal;

		// Token: 0x04000505 RID: 1285
		public AudioEventFilter filter;

		// Token: 0x04000506 RID: 1286
		private static int nextId = 1;
	}
}
