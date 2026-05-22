using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000DA RID: 218
public class Arpeggio : Playback
{
	// Token: 0x17000195 RID: 405
	// (get) Token: 0x0600074C RID: 1868 RVA: 0x0002EC63 File Offset: 0x0002CE63
	// (set) Token: 0x0600074D RID: 1869 RVA: 0x0002EC6B File Offset: 0x0002CE6B
	public int Flam_Limit { get; set; }

	// Token: 0x17000196 RID: 406
	// (get) Token: 0x0600074E RID: 1870 RVA: 0x0002EC74 File Offset: 0x0002CE74
	// (set) Token: 0x0600074F RID: 1871 RVA: 0x0002EC7C File Offset: 0x0002CE7C
	public int Rhythm { get; set; }

	// Token: 0x06000750 RID: 1872 RVA: 0x0002EC85 File Offset: 0x0002CE85
	public Arpeggio(AudioEventFilter filter, string prefix, float gain = 1f, int step = -1, float pitchVar = 0f, string scenario = "")
		: base(filter, false)
	{
		this.prefix = prefix;
		this.gain = gain;
		this.step = step;
		this.pitchVar = pitchVar;
		this.scenario = scenario;
	}

	// Token: 0x06000751 RID: 1873 RVA: 0x0002ECC0 File Offset: 0x0002CEC0
	public override void Reset()
	{
		this.isFlamming = false;
		this.flamCount = 0;
		this.voices.Clear();
	}

	// Token: 0x06000752 RID: 1874 RVA: 0x0002ECDB File Offset: 0x0002CEDB
	public override void Update()
	{
		this.voices.RemoveAll((AudioSample v) => v.CanRecycle);
	}

	// Token: 0x06000753 RID: 1875 RVA: 0x0002ED08 File Offset: 0x0002CF08
	protected override void OnPulse()
	{
		if (!base.GetEvents(this.Flam_Limit + 1))
		{
			return;
		}
		this.PlayArpeggio();
	}

	// Token: 0x06000754 RID: 1876 RVA: 0x0002ED24 File Offset: 0x0002CF24
	private void PlayArpeggio()
	{
		bool flag = ((this.step == -1) ? (this.pulse.StepIndex == 0) : (this.pulse.StepIndex == this.step));
		if (this.scenario == "PeepEmbarks")
		{
			flag = this.absoluteStep % this.Rhythm == 0;
		}
		int i = 0;
		while (i < this.audioEvents.Count)
		{
			AudioEvent audioEvent = this.audioEvents[i];
			this.suffix = ((this.scenario == "PeepEmbarks") ? base.GetCurrentNote(this.audioEvents[i].LineIndex, 0) : this.audioEvents[i].PeepType.ToString());
			string text = this.prefix + "_" + this.suffix;
			if (!this.isFlamming)
			{
				if (flag)
				{
					AudioSample audioSample = AudioPlayer.PlayStatic(text, base.IsImportant, audioEvent.Pan, this.time, this.GetGain(audioEvent), base.GetPitch(), 0.0);
					this.LimitVoices(audioSample);
					this.audioEvents.RemoveAt(i);
					this.isFlamming = this.audioEvents.Count > 0;
					return;
				}
				break;
			}
			else
			{
				if (this.isFlamming)
				{
					this.flamCount++;
					AudioSample audioSample2 = AudioPlayer.PlayStatic(text, base.IsImportant, audioEvent.Pan, this.time, this.GetGain(audioEvent), base.GetPitch(), 0.0);
					this.LimitVoices(audioSample2);
					this.audioEvents.RemoveAt(i);
					if (this.audioEvents.Count == 0)
					{
						this.isFlamming = false;
						this.flamCount = 0;
					}
					return;
				}
				i++;
			}
		}
	}

	// Token: 0x06000755 RID: 1877 RVA: 0x0002EEF0 File Offset: 0x0002D0F0
	private void LimitVoices(AudioSample voice)
	{
		if (this.scenario == "PeepEmbarks")
		{
			int num = ((Playback.VoiceLimit_Static > 0) ? Playback.VoiceLimit_Static : 2);
			if (voice != null)
			{
				this.voices.Add(voice);
			}
			if (this.voices.Count > num)
			{
				if (Playback.VoiceLimit_FadeTime > 0.0)
				{
					this.voices[0].FadeOutAndStop(Playback.VoiceLimit_FadeTime);
				}
				else
				{
					this.voices[0].ElegantStop();
				}
				this.voices.RemoveAt(0);
			}
		}
	}

	// Token: 0x06000756 RID: 1878 RVA: 0x0002EF84 File Offset: 0x0002D184
	private float GetGain(AudioEvent e)
	{
		float num = this.gain;
		if (this.scenario == "PeepEmbarks")
		{
			num *= 1f / (float)Mathf.Max(e.Station.PeepCount, 1);
		}
		int num2 = ((this.flamCount == 0) ? 1 : (this.flamCount * 2));
		float num3 = 1f;
		if (this.scenario == "PeepAppears")
		{
			num3 = this.GetLineGainByStation(e.Station);
		}
		else if (e.Line != null)
		{
			num3 = e.Line.Gain;
		}
		return num / (float)num2 * e.Gain * num3;
	}

	// Token: 0x06000757 RID: 1879 RVA: 0x0002F024 File Offset: 0x0002D224
	private float GetLineGainByStation(Station station)
	{
		bool flag = false;
		for (int i = 0; i < this.Environment.City.LineCount; i++)
		{
			Line line = this.Environment.City.GetLine(i);
			if (line.IsSelected)
			{
				flag = true;
				if (station.IsOnLine(line))
				{
					return 1f;
				}
			}
		}
		if (flag)
		{
			return 0.25f;
		}
		return 1f;
	}

	// Token: 0x04000458 RID: 1112
	private bool isFlamming;

	// Token: 0x04000459 RID: 1113
	private int flamCount;

	// Token: 0x0400045A RID: 1114
	private string suffix;

	// Token: 0x0400045B RID: 1115
	private string prefix;

	// Token: 0x0400045C RID: 1116
	private int step;

	// Token: 0x0400045D RID: 1117
	private string scenario;

	// Token: 0x0400045E RID: 1118
	private List<AudioSample> voices = new List<AudioSample>();
}
