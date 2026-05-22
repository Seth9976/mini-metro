using System;
using System.Collections.Generic;
using GAudio;
using UnityEngine;

// Token: 0x020000E2 RID: 226
public class Playback
{
	// Token: 0x170001B7 RID: 439
	// (get) Token: 0x060007D2 RID: 2002 RVA: 0x00030ADF File Offset: 0x0002ECDF
	// (set) Token: 0x060007D3 RID: 2003 RVA: 0x00030AE7 File Offset: 0x0002ECE7
	public float[] Dynamic_Range { get; set; }

	// Token: 0x170001B8 RID: 440
	// (get) Token: 0x060007D4 RID: 2004 RVA: 0x00030AF0 File Offset: 0x0002ECF0
	// (set) Token: 0x060007D5 RID: 2005 RVA: 0x00030AF7 File Offset: 0x0002ECF7
	public static float[] FadeIn_Times { get; set; }

	// Token: 0x170001B9 RID: 441
	// (get) Token: 0x060007D6 RID: 2006 RVA: 0x00030AFF File Offset: 0x0002ECFF
	// (set) Token: 0x060007D7 RID: 2007 RVA: 0x00030B06 File Offset: 0x0002ED06
	public static double VoiceLimit_FadeTime { get; set; }

	// Token: 0x170001BA RID: 442
	// (get) Token: 0x060007D8 RID: 2008 RVA: 0x00030B0E File Offset: 0x0002ED0E
	// (set) Token: 0x060007D9 RID: 2009 RVA: 0x00030B15 File Offset: 0x0002ED15
	public static int VoiceLimit_Static { get; set; }

	// Token: 0x170001BB RID: 443
	// (get) Token: 0x060007DA RID: 2010 RVA: 0x00030B1D File Offset: 0x0002ED1D
	// (set) Token: 0x060007DB RID: 2011 RVA: 0x00030B24 File Offset: 0x0002ED24
	public static int[] Transpositions { get; set; }

	// Token: 0x060007DC RID: 2012 RVA: 0x00030B2C File Offset: 0x0002ED2C
	public Playback(AudioEventFilter filter, bool isImportant)
	{
		this.filter = filter;
		this.isImportant = isImportant;
	}

	// Token: 0x060007DD RID: 2013 RVA: 0x00030B8B File Offset: 0x0002ED8B
	public Playback(AudioEventFilter filter, bool isImportant, string[] samples, float gain = 1f)
		: this(filter, isImportant)
	{
		this.samples = samples;
		this.gain = gain;
	}

	// Token: 0x060007DE RID: 2014 RVA: 0x00030BA4 File Offset: 0x0002EDA4
	public void OnGATPulse(IGATPulseInfo pulse, double lastPulseTime)
	{
		this.pulse = pulse;
		this.master = pulse.PulseSender.MasterPulseInfo;
		this.time = pulse.PulseDspTime;
		this.lastPulseTime = lastPulseTime;
		this.absoluteStep++;
		this.absoluteStep = Math.Max(this.absoluteStep, this.master.StepIndex * pulse.NbOfSteps + pulse.StepIndex);
		if (this.time < AudioSettings.dspTime + GATInfo.AudioBufferDuration)
		{
			return;
		}
		this.OnPulse();
	}

	// Token: 0x060007DF RID: 2015 RVA: 0x00030C2E File Offset: 0x0002EE2E
	public void Activate(AudioEnvironment environment)
	{
		this.Environment = environment;
		this.EventListener.Start(new Action(this.AddEventListeners));
	}

	// Token: 0x060007E0 RID: 2016 RVA: 0x00030C4F File Offset: 0x0002EE4F
	public virtual void Deactivate()
	{
		this.absoluteStep = 0;
		this.Environment = null;
		this.EventListener.Stop();
	}

	// Token: 0x060007E1 RID: 2017 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void Pause()
	{
	}

	// Token: 0x060007E2 RID: 2018 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void Reset()
	{
	}

	// Token: 0x060007E3 RID: 2019 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void Update()
	{
	}

	// Token: 0x060007E4 RID: 2020 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void OnSampleRecycled(AudioSample sample)
	{
	}

	// Token: 0x060007E5 RID: 2021 RVA: 0x00030C6A File Offset: 0x0002EE6A
	protected void SetTransposition()
	{
		if (this.Environment != null)
		{
			this.Environment.Transposition = Playback.Transpositions.PickOne(null);
		}
	}

	// Token: 0x060007E6 RID: 2022 RVA: 0x00030C8C File Offset: 0x0002EE8C
	protected bool GetEvents(int limit = 0)
	{
		List<AudioEvent> events = AudioSystem.Instance.GetEvents(this.lastPulseTime, this.lastEventId, this.filter, (this.Environment == null) ? null : this.Environment.City);
		if (events != null && events.Count != 0)
		{
			if (events.Count > limit && limit != 0)
			{
				events.RemoveRange(limit, events.Count - limit);
			}
			this.audioEvents.AddRange(events);
			this.lastEventId = events[events.Count - 1].Id + 1;
		}
		return this.audioEvents.Count != 0;
	}

	// Token: 0x060007E7 RID: 2023 RVA: 0x00030D27 File Offset: 0x0002EF27
	protected int GetLineIndex()
	{
		return this.filter.LineIndex;
	}

	// Token: 0x060007E8 RID: 2024 RVA: 0x00030D34 File Offset: 0x0002EF34
	protected string GetCurrentNote(int lineIndex = -1, int octaveTranspose = 0)
	{
		if (this.Environment == null)
		{
			return null;
		}
		int num = ((lineIndex == -1) ? this.GetLineIndex() : lineIndex);
		string text = ((this.Environment.loadout.GetSequenceAssignment(num) == 1) ? this.Environment.GetSecondaryNote(num) : this.Environment.GetLineNote(num));
		if (octaveTranspose != 0)
		{
			int num2 = (int)char.GetNumericValue(text[text.Length - 1]);
			text = text.Remove(text.Length - 1) + (num2 + octaveTranspose).ToString();
		}
		return text;
	}

	// Token: 0x060007E9 RID: 2025 RVA: 0x00030DC2 File Offset: 0x0002EFC2
	protected int GetCityLinkCount()
	{
		if (this.Environment == null)
		{
			return 0;
		}
		return this.Environment.CityLinkCount;
	}

	// Token: 0x060007EA RID: 2026 RVA: 0x00030DD9 File Offset: 0x0002EFD9
	protected float GetOccupancyGain(float occupancyAlpha)
	{
		return Mathf.Lerp(this.Dynamic_Range[0], this.Dynamic_Range[1], occupancyAlpha * occupancyAlpha);
	}

	// Token: 0x060007EB RID: 2027 RVA: 0x00030DF3 File Offset: 0x0002EFF3
	protected float GetTrainGain(Train train)
	{
		if (train == null)
		{
			return 0f;
		}
		return this.GetOccupancyGain(Mathf.Clamp01((float)train.PeepCount / (float)train.Definition.Capacity));
	}

	// Token: 0x060007EC RID: 2028 RVA: 0x00030E20 File Offset: 0x0002F020
	protected static double GetFadeIn()
	{
		int num = 0;
		if (AudioSystem.Instance.ActivePulseTimeScale == TimeScale.Single)
		{
			num = 1;
		}
		if (AudioSystem.Instance.ActivePulseTimeScale == TimeScale.DoubleSlow)
		{
			num = 2;
		}
		if (AudioSystem.Instance.ActivePulseTimeScale == TimeScale.Double)
		{
			num = 3;
		}
		return (double)Playback.FadeIn_Times[num];
	}

	// Token: 0x060007ED RID: 2029 RVA: 0x00030E70 File Offset: 0x0002F070
	protected float GetPitch()
	{
		if (this.pitchVar <= 0f)
		{
			return this.pitch;
		}
		return RXRandom.Range(this.pitch - this.pitchVar, this.pitch + this.pitchVar);
	}

	// Token: 0x170001BC RID: 444
	// (get) Token: 0x060007EE RID: 2030 RVA: 0x00030EA5 File Offset: 0x0002F0A5
	protected bool IsImportant
	{
		get
		{
			return this.isImportant;
		}
	}

	// Token: 0x060007EF RID: 2031 RVA: 0x00004B87 File Offset: 0x00002D87
	protected virtual void OnPulse()
	{
	}

	// Token: 0x060007F0 RID: 2032 RVA: 0x00004B87 File Offset: 0x00002D87
	protected virtual void AddEventListeners()
	{
	}

	// Token: 0x060007F1 RID: 2033 RVA: 0x00030EAD File Offset: 0x0002F0AD
	public override string ToString()
	{
		return "[" + base.GetType().Name + "]";
	}

	// Token: 0x040004A8 RID: 1192
	protected AudioEnvironment Environment;

	// Token: 0x040004A9 RID: 1193
	protected double lastPulseTime;

	// Token: 0x040004AA RID: 1194
	protected IGATPulseInfo pulse;

	// Token: 0x040004AB RID: 1195
	protected IGATPulseInfo master;

	// Token: 0x040004AC RID: 1196
	protected AudioEventListener EventListener = new AudioEventListener();

	// Token: 0x040004AD RID: 1197
	protected int absoluteStep = -1;

	// Token: 0x040004AE RID: 1198
	protected double time;

	// Token: 0x040004AF RID: 1199
	protected List<AudioEvent> audioEvents = new List<AudioEvent>();

	// Token: 0x040004B0 RID: 1200
	protected int lastEventId;

	// Token: 0x040004B1 RID: 1201
	protected AudioEventFilter filter;

	// Token: 0x040004B7 RID: 1207
	protected double fadeTime;

	// Token: 0x040004B8 RID: 1208
	protected float gain = 1f;

	// Token: 0x040004B9 RID: 1209
	protected float pan = 0.5f;

	// Token: 0x040004BA RID: 1210
	protected float pitch = 1f;

	// Token: 0x040004BB RID: 1211
	protected float pitchVar;

	// Token: 0x040004BC RID: 1212
	protected string[] samples;

	// Token: 0x040004BD RID: 1213
	private bool isImportant;
}
