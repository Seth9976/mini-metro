using System;
using UnityEngine;

// Token: 0x020000DC RID: 220
public class Beat : Playback
{
	// Token: 0x17000197 RID: 407
	// (get) Token: 0x0600075B RID: 1883 RVA: 0x0002F09B File Offset: 0x0002D29B
	// (set) Token: 0x0600075C RID: 1884 RVA: 0x0002F0A3 File Offset: 0x0002D2A3
	public int StartingWeekIndex { get; set; }

	// Token: 0x17000198 RID: 408
	// (get) Token: 0x0600075D RID: 1885 RVA: 0x0002F0AC File Offset: 0x0002D2AC
	// (set) Token: 0x0600075E RID: 1886 RVA: 0x0002F0B4 File Offset: 0x0002D2B4
	public int[] Rhythms { get; set; }

	// Token: 0x17000199 RID: 409
	// (get) Token: 0x0600075F RID: 1887 RVA: 0x0002F0BD File Offset: 0x0002D2BD
	// (set) Token: 0x06000760 RID: 1888 RVA: 0x0002F0C5 File Offset: 0x0002D2C5
	public int[] Rhythms_Double { get; set; }

	// Token: 0x06000761 RID: 1889 RVA: 0x0002F0CE File Offset: 0x0002D2CE
	public Beat(AudioEventFilter filter, bool isImportant, float gain, string sample)
		: base(filter, isImportant)
	{
		this.Sample = sample;
		this.gain = gain;
	}

	// Token: 0x06000762 RID: 1890 RVA: 0x0002F0F8 File Offset: 0x0002D2F8
	public override void Reset()
	{
		this.startTime = AudioSystem.Instance.DspTime;
		this.count = 0;
		this.isPaused = false;
		Beat.RhythmIndex = (this.IsMenu() ? RXRandom.Range(0, 100) : 0);
		this.audioEvents.Clear();
	}

	// Token: 0x06000763 RID: 1891 RVA: 0x0002F148 File Offset: 0x0002D348
	protected override void OnPulse()
	{
		if (this.audioEvents.Count == 0)
		{
			base.GetEvents(1);
		}
		if (this.Environment.WeekIndex < this.StartingWeekIndex)
		{
			return;
		}
		if (this.audioEvents.Count > 0 && !this.isPaused && this.time > this.startTime + this.Delay)
		{
			this.PlaySequence();
		}
	}

	// Token: 0x06000764 RID: 1892 RVA: 0x0002F1B0 File Offset: 0x0002D3B0
	protected void PlaySequence()
	{
		int[] array = ((AudioSystem.Instance.ActivePulseTimeScale == TimeScale.Single) ? this.Rhythms : this.Rhythms_Double);
		if (this.absoluteStep % array[Beat.RhythmIndex % array.Length] == 0)
		{
			AudioPlayer.PlayStatic(this.Sample, base.IsImportant, Mathf.Lerp(0.33f, 0.66f, (float)(this.count % 3) * 0.5f), this.time, Mathf.Lerp(0f, this.gain, (this.FadeInLength == 0) ? 1f : Mathf.Pow((float)this.count / (float)this.FadeInLength, 3.1623f)), 1f, 0.0);
			this.count++;
		}
	}

	// Token: 0x06000765 RID: 1893 RVA: 0x0002F280 File Offset: 0x0002D480
	protected override void AddEventListeners()
	{
		this.EventListener.Add(new Action<AudioEvent>(this.OnTimeScaleChanged), AudioEventType.TimeScaleChanged);
		AudioEventFilter audioEventFilter = new AudioEventFilter(AudioEventType.UserInterface)
		{
			UIEventType = UIEventType.Click,
			UIAudioProfile = UIAudioProfile.StartGame
		};
		this.EventListener.Add(new Action<AudioEvent>(this.OnStartGame), audioEventFilter);
		this.EventListener.Add(new Action<AudioEvent>(this.OnStartGame), AudioEventType.StartGame);
	}

	// Token: 0x06000766 RID: 1894 RVA: 0x0002F306 File Offset: 0x0002D506
	private void OnTimeScaleChanged(AudioEvent e)
	{
		this.isPaused = e.IsPaused;
	}

	// Token: 0x06000767 RID: 1895 RVA: 0x0002F314 File Offset: 0x0002D514
	protected void OnStartGame(AudioEvent e)
	{
		this.isPaused = this.IsMenu();
	}

	// Token: 0x06000768 RID: 1896 RVA: 0x0002F322 File Offset: 0x0002D522
	private bool IsMenu()
	{
		return this.Environment.City.Definition.Id == "menu";
	}

	// Token: 0x04000463 RID: 1123
	public static int RhythmIndex;

	// Token: 0x04000464 RID: 1124
	private bool isPaused;

	// Token: 0x04000468 RID: 1128
	public string Sample;

	// Token: 0x04000469 RID: 1129
	private int count;

	// Token: 0x0400046A RID: 1130
	private double startTime;

	// Token: 0x0400046B RID: 1131
	public double Delay = 3.333;

	// Token: 0x0400046C RID: 1132
	public int FadeInLength;
}
