using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x020000E7 RID: 231
public class TrainEngine : Playback
{
	// Token: 0x06000815 RID: 2069 RVA: 0x000314A4 File Offset: 0x0002F6A4
	public TrainEngine(AudioEventFilter filter, double fadeTime = 0.0, float pitch = 1f)
		: base(filter, false)
	{
		this.fadeTime = fadeTime;
		this.pitch = pitch;
	}

	// Token: 0x06000816 RID: 2070 RVA: 0x000314FE File Offset: 0x0002F6FE
	public override void Reset()
	{
		this.FadeOutSamples(-1.0);
		this.loopSamples.Clear();
		this.init = false;
		this.isPaused = false;
	}

	// Token: 0x06000817 RID: 2071 RVA: 0x00031528 File Offset: 0x0002F728
	public override void Pause()
	{
		this.FadeOutSamples(-1.0);
	}

	// Token: 0x06000818 RID: 2072 RVA: 0x00031539 File Offset: 0x0002F739
	protected override void OnPulse()
	{
		if (!base.GetEvents(0))
		{
			return;
		}
		this.PlayLoop();
	}

	// Token: 0x06000819 RID: 2073 RVA: 0x0003154C File Offset: 0x0002F74C
	private void PlayLoop()
	{
		for (int i = 0; i < this.audioEvents.Count; i++)
		{
			AudioEvent e = this.audioEvents[i];
			if (e.Train == null)
			{
				return;
			}
			if (!this.loopSamples.Exists((TrainEngine.LoopSample s) => s.train == e.Train))
			{
				this.InitCheck(e.Train);
				if (!this.isPaused)
				{
					string sampleName = this.GetSampleName(e.Train);
					TrainEngine.LoopSample loopSample = new TrainEngine.LoopSample(e.Train, sampleName, base.IsImportant, this.time + (double)RXRandom.Range(0f, 0.125f), this.GetFadeTime(), base.GetTrainGain(e.Train), (e.Train.PeepCount == 0) ? this.noisePitch : this.pitch);
					this.loopSamples.Add(loopSample);
				}
			}
		}
		this.audioEvents.Clear();
	}

	// Token: 0x0600081A RID: 2074 RVA: 0x00031664 File Offset: 0x0002F864
	private void InitCheck(Train train)
	{
		global::System.Random random = new global::System.Random(train.Id);
		if (!this.init)
		{
			if (train.Definition.Type == AssetType.Shinkansen)
			{
				this.instrument = "Shinkansen";
			}
			else
			{
				this.instrument = (this.AssignEngineByLine ? TrainEngine.Engines[base.GetLineIndex() % TrainEngine.Engines.Length] : ((TrainEngine.Engines.Length != 0) ? TrainEngine.Engines.PickOne(random) : null));
			}
			this.noiseID = global::UnityEngine.Random.Range(0, 7);
			this.noisePitch = (this.ARRHYTHMIC_ENGINES.Contains(this.instrument) ? RXRandom.Range(0.9438743f, 1.059463f) : 1f);
			this.init = true;
		}
	}

	// Token: 0x0600081B RID: 2075 RVA: 0x00031720 File Offset: 0x0002F920
	private string GetSampleName(Train train)
	{
		if (train == null || this.instrument == null)
		{
			return null;
		}
		string text = ((train.PeepCount == 0) ? ("Noise_" + this.noiseID.ToString()) : base.GetCurrentNote(-1, 0));
		if (text == null)
		{
			return null;
		}
		return "Engine_" + this.instrument + "_" + text;
	}

	// Token: 0x0600081C RID: 2076 RVA: 0x00031780 File Offset: 0x0002F980
	private double GetFadeTime()
	{
		double num = this.fadeTime;
		if (AudioSystem.Instance.ActivePulseTimeScale == TimeScale.Double)
		{
			num /= 2.0;
		}
		if (this.instrument == "Shinkansen" || this.Environment.City.Definition.Id == "melbourne")
		{
			num /= 2.0;
		}
		return num;
	}

	// Token: 0x0600081D RID: 2077 RVA: 0x000317F4 File Offset: 0x0002F9F4
	protected override void AddEventListeners()
	{
		this.EventListener.Add(new Action<AudioEvent>(this.OnTrainStopping), AudioEventType.TrainStopping);
		this.EventListener.Add(new Action<AudioEvent>(this.OnGameOver), AudioEventType.GameOver);
		this.EventListener.Add(new Action<AudioEvent>(this.OnScreenTransitionIn), UIEventType.ScreenTransitionIn, UIAudioProfile.None);
		this.EventListener.Add(new Action<AudioEvent>(this.OnScreenTransitionOut), UIEventType.ScreenTransitionOut, UIAudioProfile.None);
		this.EventListener.Add(new Action<AudioEvent>(this.OnTimeScaleChanged), AudioEventType.TimeScaleChanged);
	}

	// Token: 0x0600081E RID: 2078 RVA: 0x0003188E File Offset: 0x0002FA8E
	public override void Deactivate()
	{
		base.Deactivate();
		this.FadeOutSamples(-1.0);
		this.loopSamples.Clear();
	}

	// Token: 0x0600081F RID: 2079 RVA: 0x000318B0 File Offset: 0x0002FAB0
	private void OnTrainStopping(AudioEvent e)
	{
		int i = 0;
		while (i < this.loopSamples.Count)
		{
			if (this.loopSamples[i].train == e.Train)
			{
				this.loopSamples[i].FadeOut(this.fadeTime);
				this.loopSamples.RemoveAt(i);
			}
			else
			{
				i++;
			}
		}
	}

	// Token: 0x06000820 RID: 2080 RVA: 0x00031911 File Offset: 0x0002FB11
	private void OnGameOver(AudioEvent e)
	{
		this.FadeOutSamples(-1.0);
		this.loopSamples.Clear();
	}

	// Token: 0x06000821 RID: 2081 RVA: 0x0003192D File Offset: 0x0002FB2D
	private void OnScreenTransitionIn(AudioEvent e)
	{
		this.FadeOutSamples((double)e.Duration);
	}

	// Token: 0x06000822 RID: 2082 RVA: 0x0003193C File Offset: 0x0002FB3C
	private void OnScreenTransitionOut(AudioEvent e)
	{
		if (e.GameScreen == GameScreen.NewAsset)
		{
			for (int i = 0; i < this.loopSamples.Count; i++)
			{
				this.loopSamples[i].Restart(this.GetSampleName(this.loopSamples[i].train));
			}
			return;
		}
		if (e.GameScreen != GameScreen.Statistics && !e.NextScreen)
		{
			this.FadeInSamples();
		}
	}

	// Token: 0x06000823 RID: 2083 RVA: 0x000319A8 File Offset: 0x0002FBA8
	private void OnTimeScaleChanged(AudioEvent e)
	{
		this.isPaused = e.IsPaused;
		if (e.IsPaused)
		{
			this.FadeOutSamples(-1.0);
			return;
		}
		this.FadeInSamples();
	}

	// Token: 0x06000824 RID: 2084 RVA: 0x000319D4 File Offset: 0x0002FBD4
	private void FadeOutSamples(double fadeTimeOverride = -1.0)
	{
		double num = ((fadeTimeOverride > 0.0) ? fadeTimeOverride : this.fadeTime);
		for (int i = 0; i < this.loopSamples.Count; i++)
		{
			this.loopSamples[i].FadeOut(num);
		}
	}

	// Token: 0x06000825 RID: 2085 RVA: 0x00031A20 File Offset: 0x0002FC20
	private void FadeInSamples()
	{
		if (!this.isPaused)
		{
			for (int i = 0; i < this.loopSamples.Count; i++)
			{
				this.loopSamples[i].FadeIn();
			}
		}
	}

	// Token: 0x040004D0 RID: 1232
	private readonly List<string> ARRHYTHMIC_ENGINES = new List<string> { "Shinkansen", "Scooter", "Orange" };

	// Token: 0x040004D1 RID: 1233
	public static string[] Engines;

	// Token: 0x040004D2 RID: 1234
	public bool AssignEngineByLine;

	// Token: 0x040004D3 RID: 1235
	private List<TrainEngine.LoopSample> loopSamples = new List<TrainEngine.LoopSample>();

	// Token: 0x040004D4 RID: 1236
	private int noiseID;

	// Token: 0x040004D5 RID: 1237
	private float noisePitch;

	// Token: 0x040004D6 RID: 1238
	private string instrument;

	// Token: 0x040004D7 RID: 1239
	private bool init;

	// Token: 0x040004D8 RID: 1240
	private bool isPaused;

	// Token: 0x020000E8 RID: 232
	private class LoopSample
	{
		// Token: 0x06000826 RID: 2086 RVA: 0x00031A5C File Offset: 0x0002FC5C
		public LoopSample(Train train, string sampleName, bool isImportant, double dspTime, double fadeTime, float gain, float pitch)
		{
			this.train = train;
			this.isImportant = isImportant;
			if (train != null && train.Locomotive != null)
			{
				this.sample = AudioPlayer.LoopDynamic(sampleName, isImportant, train.Locomotive.PanInfo, dspTime, fadeTime, gain, pitch);
			}
			else
			{
				global::Metro.Debug.LogWarning("TrainEngine.LoopSample created with dud train ({0}).", new object[] { train });
			}
			this.sampleName = sampleName;
			this.fadeTime = fadeTime;
			this.gain = gain;
			this.pitch = pitch;
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x00031AE0 File Offset: 0x0002FCE0
		public void Restart(string sampleName)
		{
			if (this.train == null || this.train.Locomotive == null)
			{
				return;
			}
			if (this.sample == null)
			{
				this.sample = AudioPlayer.LoopDynamic(sampleName, this.isImportant, this.train.Locomotive.PanInfo, -1.0, this.fadeTime, this.gain, this.pitch);
			}
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x00031B48 File Offset: 0x0002FD48
		public void FadeIn()
		{
			if (this.sample == null)
			{
				if (this.train == null || this.train.Locomotive == null)
				{
					return;
				}
				this.sample = AudioPlayer.LoopDynamic(this.sampleName, this.isImportant, this.train.Locomotive.PanInfo, -1.0, this.fadeTime, this.gain, this.pitch);
			}
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x00031BB5 File Offset: 0x0002FDB5
		public void FadeOut(double fadeTime)
		{
			if (this.sample != null)
			{
				this.sample.FadeOutAndStop(fadeTime);
				this.sample = null;
			}
		}

		// Token: 0x040004D9 RID: 1241
		public Train train;

		// Token: 0x040004DA RID: 1242
		private AudioSample sample;

		// Token: 0x040004DB RID: 1243
		private string sampleName;

		// Token: 0x040004DC RID: 1244
		private double fadeTime;

		// Token: 0x040004DD RID: 1245
		private float gain;

		// Token: 0x040004DE RID: 1246
		private float pitch;

		// Token: 0x040004DF RID: 1247
		private bool isImportant;
	}
}
