using System;
using UnityEngine;

// Token: 0x020000E0 RID: 224
public class Metronome : Playback
{
	// Token: 0x060007BA RID: 1978 RVA: 0x000305AE File Offset: 0x0002E7AE
	public Metronome(AudioEventFilter filter, string[] samples, bool isImportant, float gain = 1f, string scenario = "")
		: base(filter, isImportant, samples, gain)
	{
		this.scenario = scenario;
	}

	// Token: 0x060007BB RID: 1979 RVA: 0x000305CA File Offset: 0x0002E7CA
	public override void Reset()
	{
		this.paused = true;
		this.playCount = 0;
	}

	// Token: 0x060007BC RID: 1980 RVA: 0x000305DA File Offset: 0x0002E7DA
	protected override void OnPulse()
	{
		if (!(this.scenario == "Click") && this.scenario == "Clock" && this.paused)
		{
			this.playCount = 0;
			return;
		}
		this.Play();
	}

	// Token: 0x060007BD RID: 1981 RVA: 0x00030618 File Offset: 0x0002E818
	private void Play()
	{
		float num = this.gain;
		if (this.scenario == "Clock")
		{
			if (this.playCount == 13)
			{
				this.paused = true;
				return;
			}
			num = Mathf.Lerp(this.gain, 0f, Mathf.Pow((float)this.playCount / 13f, 0.31623f));
			this.playCount = ((this.playCount == 13) ? 0 : (this.playCount + 1));
		}
		AudioPlayer.PlayStatic(this.samples[0], base.IsImportant, 0.5f, this.time, num, 1f, 0.0);
	}

	// Token: 0x060007BE RID: 1982 RVA: 0x000306C4 File Offset: 0x0002E8C4
	protected override void AddEventListeners()
	{
		if (this.scenario != "Clock")
		{
			return;
		}
		AudioEventFilter audioEventFilter = new AudioEventFilter(UIEventType.Click, UIAudioProfile.None, GameScreen.None)
		{
			UIAudioProfile = (UIAudioProfile.Play | UIAudioProfile.FastForward)
		};
		this.EventListener.Add(new Action<AudioEvent>(this.OnGameSpeedChange), audioEventFilter);
		this.EventListener.Add(new Action<AudioEvent>(this.OnScreenTransitionIn), UIEventType.ScreenTransitionIn, UIAudioProfile.None);
		this.EventListener.Add(new Action<AudioEvent>(this.OnScreenTransitionOut), UIEventType.ScreenTransitionOut, UIAudioProfile.None);
		this.EventListener.Add(new Action<AudioEvent>(this.OnTimeScaleChanged), AudioEventType.TimeScaleChanged);
	}

	// Token: 0x060007BF RID: 1983 RVA: 0x00030769 File Offset: 0x0002E969
	private void OnGameSpeedChange(AudioEvent e)
	{
		this.playCount = 0;
		this.paused = false;
	}

	// Token: 0x060007C0 RID: 1984 RVA: 0x00030779 File Offset: 0x0002E979
	private void OnScreenTransitionIn(AudioEvent e)
	{
		this.paused = true;
		this.exitingMenu = false;
	}

	// Token: 0x060007C1 RID: 1985 RVA: 0x00030789 File Offset: 0x0002E989
	private void OnScreenTransitionOut(AudioEvent e)
	{
		this.exitingMenu = true;
	}

	// Token: 0x060007C2 RID: 1986 RVA: 0x00030794 File Offset: 0x0002E994
	private void OnTimeScaleChanged(AudioEvent e)
	{
		TimeScale activePulseTimeScale = AudioSystem.Instance.ActivePulseTimeScale;
		if (this.exitingMenu)
		{
			this.exitingMenu = false;
			this.paused = true;
		}
		else if (activePulseTimeScale == TimeScale.SingleSlow || activePulseTimeScale == TimeScale.DoubleSlow)
		{
			this.paused = true;
		}
		else
		{
			this.paused = this.Environment.City.Game.IsPaused;
		}
		if (!this.paused)
		{
			this.playCount = 0;
		}
	}

	// Token: 0x040004A0 RID: 1184
	private string scenario;

	// Token: 0x040004A1 RID: 1185
	private bool exitingMenu;

	// Token: 0x040004A2 RID: 1186
	private int playCount;

	// Token: 0x040004A3 RID: 1187
	private const int playCountLimit = 13;

	// Token: 0x040004A4 RID: 1188
	private bool paused = true;
}
