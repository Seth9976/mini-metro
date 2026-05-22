using System;
using Metro;
using UnityEngine;

// Token: 0x020000DE RID: 222
public class LineLoop : Playback
{
	// Token: 0x1700019A RID: 410
	// (get) Token: 0x0600076C RID: 1900 RVA: 0x0002F42B File Offset: 0x0002D62B
	// (set) Token: 0x0600076D RID: 1901 RVA: 0x0002F433 File Offset: 0x0002D633
	public double Swing { get; set; }

	// Token: 0x1700019B RID: 411
	// (get) Token: 0x0600076E RID: 1902 RVA: 0x0002F43C File Offset: 0x0002D63C
	// (set) Token: 0x0600076F RID: 1903 RVA: 0x0002F444 File Offset: 0x0002D644
	public int[] Swing_Range { get; set; }

	// Token: 0x1700019C RID: 412
	// (get) Token: 0x06000770 RID: 1904 RVA: 0x0002F44D File Offset: 0x0002D64D
	// (set) Token: 0x06000771 RID: 1905 RVA: 0x0002F455 File Offset: 0x0002D655
	public int[] Steps_Double { get; set; }

	// Token: 0x1700019D RID: 413
	// (get) Token: 0x06000772 RID: 1906 RVA: 0x0002F45E File Offset: 0x0002D65E
	// (set) Token: 0x06000773 RID: 1907 RVA: 0x0002F466 File Offset: 0x0002D666
	public int[] Steps_5BarTriplet { get; set; }

	// Token: 0x1700019E RID: 414
	// (get) Token: 0x06000774 RID: 1908 RVA: 0x0002F46F File Offset: 0x0002D66F
	// (set) Token: 0x06000775 RID: 1909 RVA: 0x0002F477 File Offset: 0x0002D677
	public int[] Steps_DottedWhole { get; set; }

	// Token: 0x1700019F RID: 415
	// (get) Token: 0x06000776 RID: 1910 RVA: 0x0002F480 File Offset: 0x0002D680
	// (set) Token: 0x06000777 RID: 1911 RVA: 0x0002F488 File Offset: 0x0002D688
	public int[] Steps_4BarTriplet { get; set; }

	// Token: 0x170001A0 RID: 416
	// (get) Token: 0x06000778 RID: 1912 RVA: 0x0002F491 File Offset: 0x0002D691
	// (set) Token: 0x06000779 RID: 1913 RVA: 0x0002F499 File Offset: 0x0002D699
	public int[] Steps_Whole { get; set; }

	// Token: 0x170001A1 RID: 417
	// (get) Token: 0x0600077A RID: 1914 RVA: 0x0002F4A2 File Offset: 0x0002D6A2
	// (set) Token: 0x0600077B RID: 1915 RVA: 0x0002F4AA File Offset: 0x0002D6AA
	public int[] Steps_DottedHalf { get; set; }

	// Token: 0x170001A2 RID: 418
	// (get) Token: 0x0600077C RID: 1916 RVA: 0x0002F4B3 File Offset: 0x0002D6B3
	// (set) Token: 0x0600077D RID: 1917 RVA: 0x0002F4BB File Offset: 0x0002D6BB
	public int[] Steps_2BarTriplet { get; set; }

	// Token: 0x170001A3 RID: 419
	// (get) Token: 0x0600077E RID: 1918 RVA: 0x0002F4C4 File Offset: 0x0002D6C4
	// (set) Token: 0x0600077F RID: 1919 RVA: 0x0002F4CC File Offset: 0x0002D6CC
	public int[] Steps_Half { get; set; }

	// Token: 0x170001A4 RID: 420
	// (get) Token: 0x06000780 RID: 1920 RVA: 0x0002F4D5 File Offset: 0x0002D6D5
	// (set) Token: 0x06000781 RID: 1921 RVA: 0x0002F4DD File Offset: 0x0002D6DD
	public int[] Steps_1BarTriplet { get; set; }

	// Token: 0x170001A5 RID: 421
	// (get) Token: 0x06000782 RID: 1922 RVA: 0x0002F4E6 File Offset: 0x0002D6E6
	// (set) Token: 0x06000783 RID: 1923 RVA: 0x0002F4EE File Offset: 0x0002D6EE
	public int[] Steps_Quarter { get; set; }

	// Token: 0x170001A6 RID: 422
	// (get) Token: 0x06000784 RID: 1924 RVA: 0x0002F4F7 File Offset: 0x0002D6F7
	// (set) Token: 0x06000785 RID: 1925 RVA: 0x0002F4FF File Offset: 0x0002D6FF
	public int[] Steps_4BarQuintuplet { get; set; }

	// Token: 0x170001A7 RID: 423
	// (get) Token: 0x06000786 RID: 1926 RVA: 0x0002F508 File Offset: 0x0002D708
	// (set) Token: 0x06000787 RID: 1927 RVA: 0x0002F510 File Offset: 0x0002D710
	public int[] Steps_3BarQuintuplet { get; set; }

	// Token: 0x170001A8 RID: 424
	// (get) Token: 0x06000788 RID: 1928 RVA: 0x0002F519 File Offset: 0x0002D719
	// (set) Token: 0x06000789 RID: 1929 RVA: 0x0002F521 File Offset: 0x0002D721
	public int[] Steps_2BarQuintuplet { get; set; }

	// Token: 0x170001A9 RID: 425
	// (get) Token: 0x0600078A RID: 1930 RVA: 0x0002F52A File Offset: 0x0002D72A
	// (set) Token: 0x0600078B RID: 1931 RVA: 0x0002F532 File Offset: 0x0002D732
	public int[] Steps_4BarSeptuplet { get; set; }

	// Token: 0x170001AA RID: 426
	// (get) Token: 0x0600078C RID: 1932 RVA: 0x0002F53B File Offset: 0x0002D73B
	// (set) Token: 0x0600078D RID: 1933 RVA: 0x0002F543 File Offset: 0x0002D743
	public int[] Steps_3BarSeptuplet { get; set; }

	// Token: 0x170001AB RID: 427
	// (get) Token: 0x0600078E RID: 1934 RVA: 0x0002F54C File Offset: 0x0002D74C
	// (set) Token: 0x0600078F RID: 1935 RVA: 0x0002F554 File Offset: 0x0002D754
	public int[] Steps_2BarSeptuplet { get; set; }

	// Token: 0x170001AC RID: 428
	// (get) Token: 0x06000790 RID: 1936 RVA: 0x0002F55D File Offset: 0x0002D75D
	// (set) Token: 0x06000791 RID: 1937 RVA: 0x0002F565 File Offset: 0x0002D765
	public float Octave_Chance { get; set; }

	// Token: 0x170001AD RID: 429
	// (get) Token: 0x06000792 RID: 1938 RVA: 0x0002F56E File Offset: 0x0002D76E
	// (set) Token: 0x06000793 RID: 1939 RVA: 0x0002F576 File Offset: 0x0002D776
	public bool EmptyStations_Mute { get; set; }

	// Token: 0x170001AE RID: 430
	// (get) Token: 0x06000794 RID: 1940 RVA: 0x0002F57F File Offset: 0x0002D77F
	// (set) Token: 0x06000795 RID: 1941 RVA: 0x0002F587 File Offset: 0x0002D787
	public bool EmptyStations_DuckPrev { get; set; }

	// Token: 0x06000796 RID: 1942 RVA: 0x0002F590 File Offset: 0x0002D790
	public LineLoop(AudioEventFilter filter, bool isImportant, int[] rhythms, float pitchVar = 0f)
		: base(filter, isImportant)
	{
		this.rhythms = rhythms.ToPalindrome();
		this.pitchVar = pitchVar;
	}

	// Token: 0x06000797 RID: 1943 RVA: 0x0002F5B0 File Offset: 0x0002D7B0
	public override void Reset()
	{
		this.paused = false;
		this.e = null;
		this.s = null;
		this.rhythm_offset = this.rhythms.GetRandomIndex<int>();
		this.rhythm = 0;
		this.steps = new int[1];
		this.startingStepUpdated = false;
		this.startingStep = 0;
		this.liveLinkCount_last = 0;
		this.playCount = 0;
		this.shapeIndex = 0;
		this.audioEvents.Clear();
		base.SetTransposition();
	}

	// Token: 0x06000798 RID: 1944 RVA: 0x0002F62C File Offset: 0x0002D82C
	protected override void OnPulse()
	{
		base.GetEvents(0);
		if (this.paused)
		{
			return;
		}
		if (this.audioEvents.Count > 0)
		{
			this.GetNewestEvent();
			this.UpdateNote();
		}
		if (this.e == null || !this.e.IsLineActive || this.e.LineChangeType == LineChangeType.Created)
		{
			return;
		}
		if (this.OnDesiredStep())
		{
			this.PlaySequence();
		}
	}

	// Token: 0x06000799 RID: 1945 RVA: 0x0002F698 File Offset: 0x0002D898
	private void GetNewestEvent()
	{
		this.e = this.audioEvents[0];
		for (int i = 1; i < this.audioEvents.Count; i++)
		{
			if (this.audioEvents[i].Id > this.e.Id)
			{
				this.e = this.audioEvents[i];
			}
		}
		this.audioEvents.Clear();
	}

	// Token: 0x0600079A RID: 1946 RVA: 0x0002F708 File Offset: 0x0002D908
	private void UpdateNote()
	{
		if (this.e == null || !this.e.IsLineActive)
		{
			this.Environment.RecycleLineNote(base.GetLineIndex());
			return;
		}
		if (this.e.Line.LiveLinkCount != this.liveLinkCount_last)
		{
			this.UpdateRhythm();
			if (!this.Environment.City.Game.IsEditModeActive && this.Environment.GetStablestLineIndex(base.GetLineIndex()) == base.GetLineIndex() && this.liveLinkCount_last > 1)
			{
				this.Environment.UpdateLineNote(base.GetLineIndex());
				Beat.RhythmIndex++;
			}
			if (this.e.LineChangeType != LineChangeType.Created)
			{
				this.liveLinkCount_last = this.e.Line.LiveLinkCount;
			}
		}
	}

	// Token: 0x0600079B RID: 1947 RVA: 0x0002F7D8 File Offset: 0x0002D9D8
	private void UpdateRhythm()
	{
		int num = this.rhythm;
		this.rhythm = ((this.e.Line.LiveLinkCount > 0) ? this.rhythms[(this.rhythm_offset + this.e.Line.LiveLinkCount - 1) % this.rhythms.Length] : this.rhythm);
		if (this.rhythm == 0)
		{
			global::Metro.Debug.LogWarning("LineLoop: rhythm == 0! rhythm = {0} > 0 ? rhythms[({1} + {0} - 1) % {2}] : {3}", new object[]
			{
				this.e.Line.LiveLinkCount,
				this.rhythm_offset,
				this.rhythms.Length,
				num
			});
		}
		if (this.rhythm == (int)((float)this.pulse.NbOfSteps * 2f))
		{
			this.steps = this.Steps_Double;
		}
		else if (this.rhythm == (int)((float)this.pulse.NbOfSteps * 1.6666666f))
		{
			this.steps = this.Steps_5BarTriplet;
		}
		else if (this.rhythm == (int)((float)this.pulse.NbOfSteps * 1.5f))
		{
			this.steps = this.Steps_DottedWhole;
		}
		else if (this.rhythm == (int)((float)this.pulse.NbOfSteps * 1.3333334f))
		{
			this.steps = this.Steps_4BarTriplet;
		}
		else if (this.rhythm == (int)((float)this.pulse.NbOfSteps * 1f))
		{
			this.steps = this.Steps_Whole;
		}
		else if (this.rhythm == (int)((float)this.pulse.NbOfSteps * 0.75f))
		{
			this.steps = this.Steps_DottedHalf;
		}
		else if (this.rhythm == (int)((float)this.pulse.NbOfSteps * 0.5f))
		{
			this.steps = this.Steps_Half;
		}
		else if (this.rhythm == (int)((float)this.pulse.NbOfSteps * 0.6666667f))
		{
			this.steps = this.Steps_2BarTriplet;
		}
		else if (this.rhythm == (int)((float)this.pulse.NbOfSteps * 0.33333334f))
		{
			this.steps = this.Steps_1BarTriplet;
		}
		else if (this.rhythm == (int)((float)this.pulse.NbOfSteps * 0.25f))
		{
			this.steps = this.Steps_Quarter;
		}
		else if (this.rhythm == (int)((float)this.pulse.NbOfSteps * 0.8f))
		{
			this.steps = this.Steps_4BarQuintuplet;
		}
		else if (this.rhythm == (int)((float)this.pulse.NbOfSteps * 0.6f))
		{
			this.steps = this.Steps_3BarQuintuplet;
		}
		else if (this.rhythm == (int)((float)this.pulse.NbOfSteps * 0.4f))
		{
			this.steps = this.Steps_2BarQuintuplet;
		}
		else if (this.rhythm == (int)((float)this.pulse.NbOfSteps * 0.5714286f))
		{
			this.steps = this.Steps_4BarSeptuplet;
		}
		else if (this.rhythm == (int)((float)this.pulse.NbOfSteps * 0.42857143f))
		{
			this.steps = this.Steps_3BarSeptuplet;
		}
		else if (this.rhythm == (int)((float)this.pulse.NbOfSteps * 0.2857143f))
		{
			this.steps = this.Steps_2BarSeptuplet;
		}
		else
		{
			this.steps = new int[1];
		}
		this.startingStepUpdated = false;
	}

	// Token: 0x0600079C RID: 1948 RVA: 0x0002FB58 File Offset: 0x0002DD58
	private bool OnDesiredStep()
	{
		if (!this.startingStepUpdated)
		{
			for (int i = 0; i < this.steps.Length; i++)
			{
				if (this.rhythm == 0 || (this.pulse.StepIndex - this.steps[i]) % this.rhythm == 0)
				{
					this.playCount = ((this.rhythm == 0 || this.pulse.StepIndex == 0) ? 0 : (this.pulse.StepIndex / this.rhythm));
					this.startingStep = (Mathf.Approximately(Audio.GetLineEfficiency(this.filter.LineIndex, true), 1f) ? 0 : this.steps[i]);
					this.startingStepUpdated = true;
					return true;
				}
			}
			return false;
		}
		return this.rhythm != 0 && (this.absoluteStep - this.startingStep) % this.rhythm == 0;
	}

	// Token: 0x0600079D RID: 1949 RVA: 0x0002FC3C File Offset: 0x0002DE3C
	private void PlaySequence()
	{
		this.shapeIndex = (this.shapeIndex + 1) % this.s.StationCount;
		Station station = this.s.GetStation(this.shapeIndex).Station ?? null;
		bool flag = false;
		if (this.EmptyStations_Mute && this.EmptyStations_DuckPrev)
		{
			this.Environment.LimitVoices(Playback.VoiceLimit_FadeTime, Playback.VoiceLimit_Static);
			flag = true;
		}
		if (station != null && (!this.EmptyStations_Mute || (this.s.StationCount > 0 && station != null && station.PeepCount > 0)))
		{
			string text = ((this.s.StationCount > 0) ? station.Type.ToString() : "CIRCLE");
			string currentNote = base.GetCurrentNote(this.e.LineIndex, this.Octave_Chance.Odds() ? 1 : 0);
			string text2 = "LineLoop_" + text + "_" + currentNote;
			if (!flag)
			{
				this.Environment.LimitVoices(Playback.VoiceLimit_FadeTime, Playback.VoiceLimit_Static);
			}
			double fadeIn = Playback.GetFadeIn();
			float num = 1f / (float)(station.LineCount + 1);
			double num2 = fadeIn - (double)num * (fadeIn / (double)station.PeepCapacity) * (double)Mathf.Clamp(station.PeepCount, 0, station.PeepCapacity);
			AudioSample audioSample = AudioPlayer.PlayStatic(text2, base.IsImportant, this.s.GetStation(this.shapeIndex).Pan, this.time + this.GetSwing(), this.GetGain(), base.GetPitch(), num2);
			this.Environment.AddVoice(audioSample);
		}
		this.playCount++;
	}

	// Token: 0x0600079E RID: 1950 RVA: 0x0002FDF0 File Offset: 0x0002DFF0
	private float GetGain()
	{
		float num = 0f;
		float num2 = 1f;
		if (this.s.StationCount > 0 && this.s.GetStation(this.shapeIndex).Station != null)
		{
			Station station = this.s.GetStation(this.shapeIndex).Station;
			StationType type = station.Type;
			if (type <= StationType.DIAMOND)
			{
				if (type != StationType.CROSS && type != StationType.DIAMOND)
				{
					goto IL_0085;
				}
			}
			else if (type != StationType.EGG && type != StationType.PENTAGON)
			{
				goto IL_0085;
			}
			num2 = 0.75f;
			IL_0085:
			bool flag = station.PeepCount == 0;
			bool flag2 = station.NumPeepsOverCapacity > 0;
			float num3 = (float)Mathf.Max(station.LineCount, 1);
			float num4 = (float)station.PeepCount / (float)station.PeepCapacity;
			float num5 = Mathf.Max(num4, 0.85714287f);
			num4 = (flag ? 0f : (flag2 ? (1f / num3) : (num5 * num4 / num3)));
			num = base.GetOccupancyGain(num4);
		}
		return num2 * num * this.Environment.GetLineGain(base.GetLineIndex());
	}

	// Token: 0x0600079F RID: 1951 RVA: 0x0002FF04 File Offset: 0x0002E104
	private double GetSwing()
	{
		double num = 0.0;
		int num2 = 2;
		float num3 = (float)this.rhythm / (float)this.pulse.NbOfSteps;
		bool flag = Mathf.Approximately(num3, 0.33333334f);
		bool flag2 = Mathf.Approximately(num3, 0.6666667f);
		bool flag3 = Mathf.Approximately(num3, 1.3333334f);
		if (flag || flag2 || flag3)
		{
			num2 = 3;
		}
		if (this.playCount % num2 == num2 - 1 && this.rhythm.IsWithin(this.Swing_Range[0], this.Swing_Range[1]))
		{
			num = this.pulse.PulseDuration * this.Swing * (double)this.rhythm;
		}
		return num;
	}

	// Token: 0x060007A0 RID: 1952 RVA: 0x0002FFA8 File Offset: 0x0002E1A8
	protected override void AddEventListeners()
	{
		this.EventListener.Add(new Action<AudioEvent>(this.OnGameRestart), AudioEventType.GameRestart);
		this.EventListener.Add(new Action<AudioEvent>(this.OnScreenTransitionIn), UIEventType.ScreenTransitionIn, UIAudioProfile.None);
		this.EventListener.Add(new Action<AudioEvent>(this.OnScreenTransitionOut), UIEventType.ScreenTransitionOut, UIAudioProfile.None);
		AudioEventFilter audioEventFilter = new AudioEventFilter(AudioEventType.LineChanged)
		{
			LineIndex = base.GetLineIndex()
		};
		this.EventListener.Add(new Action<AudioEvent>(this.UpdateStations), audioEventFilter);
		DevAudioView.Instance.SetLineLoop(base.GetLineIndex(), this);
	}

	// Token: 0x060007A1 RID: 1953 RVA: 0x00030050 File Offset: 0x0002E250
	private void OnScreenTransitionIn(AudioEvent e)
	{
		this.paused = false;
		GameScreen gameScreen = e.GameScreen;
		if (gameScreen <= GameScreen.GameOver || gameScreen == GameScreen.Statistics)
		{
			this.paused = true;
		}
	}

	// Token: 0x060007A2 RID: 1954 RVA: 0x0003007A File Offset: 0x0002E27A
	private void OnScreenTransitionOut(AudioEvent e)
	{
		if (e.GameScreen == GameScreen.Statistics)
		{
			return;
		}
		if (e.GameScreen == GameScreen.GameOver || e.GameScreen == GameScreen.Pause)
		{
			this.paused = e.NextScreen;
			return;
		}
		this.paused = false;
	}

	// Token: 0x060007A3 RID: 1955 RVA: 0x000300AB File Offset: 0x0002E2AB
	private void OnGameRestart(AudioEvent e)
	{
		this.Reset();
	}

	// Token: 0x060007A4 RID: 1956 RVA: 0x000300B3 File Offset: 0x0002E2B3
	private void UpdateStations(AudioEvent e)
	{
		this.s = e;
	}

	// Token: 0x170001AF RID: 431
	// (get) Token: 0x060007A5 RID: 1957 RVA: 0x000300BC File Offset: 0x0002E2BC
	public bool IsPaused
	{
		get
		{
			return this.paused;
		}
	}

	// Token: 0x170001B0 RID: 432
	// (get) Token: 0x060007A6 RID: 1958 RVA: 0x000300C4 File Offset: 0x0002E2C4
	public AudioEvent LastEvent
	{
		get
		{
			return this.e;
		}
	}

	// Token: 0x170001B1 RID: 433
	// (get) Token: 0x060007A7 RID: 1959 RVA: 0x000300CC File Offset: 0x0002E2CC
	// (set) Token: 0x060007A8 RID: 1960 RVA: 0x000300D4 File Offset: 0x0002E2D4
	public string LastSample { get; private set; }

	// Token: 0x170001B2 RID: 434
	// (get) Token: 0x060007A9 RID: 1961 RVA: 0x000300DD File Offset: 0x0002E2DD
	// (set) Token: 0x060007AA RID: 1962 RVA: 0x000300E5 File Offset: 0x0002E2E5
	public double LastSampleTime { get; private set; }

	// Token: 0x0400046F RID: 1135
	private bool paused;

	// Token: 0x04000470 RID: 1136
	private AudioEvent e;

	// Token: 0x04000471 RID: 1137
	private AudioEvent s;

	// Token: 0x04000472 RID: 1138
	private int rhythm_offset;

	// Token: 0x04000473 RID: 1139
	private int rhythm;

	// Token: 0x04000474 RID: 1140
	private int[] steps;

	// Token: 0x04000475 RID: 1141
	private bool startingStepUpdated;

	// Token: 0x04000476 RID: 1142
	private int startingStep;

	// Token: 0x04000477 RID: 1143
	private int liveLinkCount_last;

	// Token: 0x04000478 RID: 1144
	private int playCount;

	// Token: 0x04000479 RID: 1145
	private int shapeIndex;

	// Token: 0x0400047A RID: 1146
	private int[] rhythms;
}
