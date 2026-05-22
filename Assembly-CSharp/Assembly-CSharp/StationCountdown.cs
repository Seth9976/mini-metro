using System;
using UnityEngine;

// Token: 0x020000E5 RID: 229
public class StationCountdown : Playback
{
	// Token: 0x170001C0 RID: 448
	// (get) Token: 0x06000800 RID: 2048 RVA: 0x00031047 File Offset: 0x0002F247
	// (set) Token: 0x06000801 RID: 2049 RVA: 0x0003104F File Offset: 0x0002F24F
	public int[] SampleOrder { get; set; }

	// Token: 0x170001C1 RID: 449
	// (get) Token: 0x06000802 RID: 2050 RVA: 0x00031058 File Offset: 0x0002F258
	// (set) Token: 0x06000803 RID: 2051 RVA: 0x00031060 File Offset: 0x0002F260
	public float[] GainSeq { get; set; }

	// Token: 0x170001C2 RID: 450
	// (get) Token: 0x06000804 RID: 2052 RVA: 0x00031069 File Offset: 0x0002F269
	// (set) Token: 0x06000805 RID: 2053 RVA: 0x00031071 File Offset: 0x0002F271
	public int Fade_Length { get; set; }

	// Token: 0x06000806 RID: 2054 RVA: 0x0003107A File Offset: 0x0002F27A
	public StationCountdown(AudioEventFilter filter, bool isImportant, string[] samples)
		: base(filter, isImportant, samples, 1f)
	{
		this.startStep = 0;
	}

	// Token: 0x06000807 RID: 2055 RVA: 0x00031091 File Offset: 0x0002F291
	public override void Reset()
	{
		this.start = false;
		this.ready = false;
		this.Fade_Count = 0;
		this.gainIndex = 0;
		this.startStep = 0;
		this.isPaused = false;
		this.audioEvents.Clear();
	}

	// Token: 0x06000808 RID: 2056 RVA: 0x000310C8 File Offset: 0x0002F2C8
	protected override void OnPulse()
	{
		base.GetEvents(0);
		if (this.isPaused || !this.Environment.City.Game.DoStationsOvercrowd)
		{
			return;
		}
		if (this.audioEvents.Count > 0)
		{
			int i = 0;
			while (i < this.audioEvents.Count)
			{
				if (this.audioEvents[i].Station.NumPeepsOverCapacity < 1)
				{
					this.audioEvents.RemoveAt(i);
				}
				else
				{
					this.pan = this.audioEvents[i].Pan;
					i++;
				}
			}
			this.fadeIn = this.audioEvents.Count > 0;
			this.ready = true;
		}
		if (this.ready && this.pulse.StepIndex == this.startStep)
		{
			this.start = true;
		}
		if (this.start)
		{
			this.PlaySequence();
		}
	}

	// Token: 0x06000809 RID: 2057 RVA: 0x000311AC File Offset: 0x0002F3AC
	protected void PlaySequence()
	{
		if (this.GainSeq == null)
		{
			this.GainSeq = new float[] { 1f };
		}
		if (this.SampleOrder == null)
		{
			int[] array = new int[this.samples.Length];
			for (int i = 0; i < this.samples.Length; i++)
			{
				array[i] = i;
			}
			this.SampleOrder = array;
		}
		if (this.pulse.StepIndex == 0)
		{
			this.sampleIndex = 0;
			this.gainIndex = 0;
		}
		this.Fade_Count = (this.fadeIn ? Mathf.Min(this.Fade_Count + 1, this.Fade_Length) : Mathf.Max(this.Fade_Count - 1, 0));
		this.gain = Mathf.Lerp(0f, this.GainSeq[this.gainIndex], Mathf.Pow((float)this.Fade_Count / (float)this.Fade_Length, 3.1623f));
		AudioPlayer.PlayStatic(this.samples[this.SampleOrder[this.sampleIndex]], base.IsImportant, this.pan, this.time, this.gain, 1f, 0.0);
		if (this.Fade_Count == 0)
		{
			this.ready = false;
			this.start = false;
		}
		if (this.Fade_Count == this.Fade_Length)
		{
			this.fadeIn = false;
		}
		this.sampleIndex = ((this.sampleIndex >= this.SampleOrder.Length - 1) ? 0 : (this.sampleIndex + 1));
		this.gainIndex = ((this.gainIndex >= this.GainSeq.Length - 1) ? 0 : (this.gainIndex + 1));
	}

	// Token: 0x0600080A RID: 2058 RVA: 0x0003133C File Offset: 0x0002F53C
	protected override void AddEventListeners()
	{
		this.EventListener.Add(new Action<AudioEvent>(this.OnGameOver), AudioEventType.GameOver);
		this.EventListener.Add(new Action<AudioEvent>(this.OnTimeScaleChanged), AudioEventType.TimeScaleChanged);
	}

	// Token: 0x0600080B RID: 2059 RVA: 0x00031378 File Offset: 0x0002F578
	private void OnTimeScaleChanged(AudioEvent timeScaleEvent)
	{
		this.isPaused = timeScaleEvent.IsPaused;
	}

	// Token: 0x0600080C RID: 2060 RVA: 0x00031386 File Offset: 0x0002F586
	private void OnGameOver(AudioEvent transitionEvent)
	{
		this.isPaused = true;
	}

	// Token: 0x040004C4 RID: 1220
	private int Fade_Count;

	// Token: 0x040004C5 RID: 1221
	private int gainIndex;

	// Token: 0x040004C6 RID: 1222
	private bool ready;

	// Token: 0x040004C7 RID: 1223
	private int startStep;

	// Token: 0x040004C8 RID: 1224
	private bool start;

	// Token: 0x040004C9 RID: 1225
	private bool fadeIn;

	// Token: 0x040004CA RID: 1226
	private bool isPaused;

	// Token: 0x040004CE RID: 1230
	private int sampleIndex;
}
