using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000E1 RID: 225
public class PeepImpatient : Playback
{
	// Token: 0x170001B3 RID: 435
	// (get) Token: 0x060007C3 RID: 1987 RVA: 0x00030807 File Offset: 0x0002EA07
	// (set) Token: 0x060007C4 RID: 1988 RVA: 0x0003080F File Offset: 0x0002EA0F
	public float Pitch
	{
		get
		{
			return this.pitch;
		}
		set
		{
			this.pitch = value;
		}
	}

	// Token: 0x170001B4 RID: 436
	// (get) Token: 0x060007C5 RID: 1989 RVA: 0x00030818 File Offset: 0x0002EA18
	// (set) Token: 0x060007C6 RID: 1990 RVA: 0x00030820 File Offset: 0x0002EA20
	public float Pitch_Var
	{
		get
		{
			return this.pitchVar;
		}
		set
		{
			this.pitchVar = value;
		}
	}

	// Token: 0x170001B5 RID: 437
	// (get) Token: 0x060007C7 RID: 1991 RVA: 0x00030829 File Offset: 0x0002EA29
	// (set) Token: 0x060007C8 RID: 1992 RVA: 0x00030831 File Offset: 0x0002EA31
	public float Gain
	{
		get
		{
			return this.gain;
		}
		set
		{
			this.gain = value;
		}
	}

	// Token: 0x170001B6 RID: 438
	// (get) Token: 0x060007C9 RID: 1993 RVA: 0x0003083A File Offset: 0x0002EA3A
	// (set) Token: 0x060007CA RID: 1994 RVA: 0x00030842 File Offset: 0x0002EA42
	public int Event_Limit { get; set; }

	// Token: 0x060007CB RID: 1995 RVA: 0x0003084B File Offset: 0x0002EA4B
	public PeepImpatient(AudioEventFilter filter)
		: base(filter, false)
	{
	}

	// Token: 0x060007CC RID: 1996 RVA: 0x00030860 File Offset: 0x0002EA60
	public override void Reset()
	{
		this.isGameOver = false;
	}

	// Token: 0x060007CD RID: 1997 RVA: 0x00030869 File Offset: 0x0002EA69
	public override void OnSampleRecycled(AudioSample sample)
	{
		this.audioSamples.Remove(sample);
	}

	// Token: 0x060007CE RID: 1998 RVA: 0x00030878 File Offset: 0x0002EA78
	protected override void OnPulse()
	{
		if (this.isGameOver || !base.GetEvents(0))
		{
			return;
		}
		if (this.pulse.StepIndex == 1)
		{
			this.audioEvents.Clear();
			return;
		}
		int num = 1;
		int[] array = 7.ShuffleToArray(0);
		float scale = AudioSystem.Instance.ActivePulseTimeScale.Scale;
		num = Mathf.CeilToInt((float)num * scale);
		this.audioSamples.Clear();
		int num2 = Mathf.Min(new int[]
		{
			this.audioEvents.Count,
			this.Event_Limit,
			7
		});
		AudioSample audioSample;
		for (int i = 0; i < num2; i++)
		{
			audioSample = AudioPlayer.PlayStatic(string.Concat(new string[]
			{
				"peep_jump_",
				array[i].ToString(),
				"_",
				num.ToString(),
				"x"
			}), base.IsImportant, this.audioEvents[i].Pan, this.time + (double)RXRandom.Range(0.01f, 0.2f) / (double)scale, this.gain, 1f, 0.0);
			if (audioSample != null)
			{
				this.audioSamples.Add(audioSample);
			}
		}
		audioSample = AudioPlayer.PlayStatic("peep_psst_" + num.ToString() + "x", base.IsImportant, this.audioEvents[0].Pan, this.time, this.gain / 2f, 1f, 0.0);
		if (audioSample != null)
		{
			this.audioSamples.Add(audioSample);
		}
		for (int j = 0; j < this.audioSamples.Count; j++)
		{
			this.audioSamples[j].Playback = this;
		}
		this.audioEvents.Clear();
	}

	// Token: 0x060007CF RID: 1999 RVA: 0x00030A51 File Offset: 0x0002EC51
	protected override void AddEventListeners()
	{
		this.EventListener.Add(new Action<AudioEvent>(this.OnGameOver), AudioEventType.GameOver);
		this.EventListener.Add(new Action<AudioEvent>(this.OnGameContinue), AudioEventType.GameContinue);
	}

	// Token: 0x060007D0 RID: 2000 RVA: 0x00030A90 File Offset: 0x0002EC90
	private void OnGameOver(AudioEvent gameOverEvent)
	{
		this.isGameOver = true;
		for (int i = 0; i < this.audioSamples.Count; i++)
		{
			this.audioSamples[i].FadeOutAndStop(0.1);
		}
		this.audioSamples.Clear();
	}

	// Token: 0x060007D1 RID: 2001 RVA: 0x00030860 File Offset: 0x0002EA60
	private void OnGameContinue(AudioEvent gameContinueEvent)
	{
		this.isGameOver = false;
	}

	// Token: 0x040004A5 RID: 1189
	private bool isGameOver;

	// Token: 0x040004A6 RID: 1190
	private List<AudioSample> audioSamples = new List<AudioSample>();
}
