using System;

// Token: 0x020000CC RID: 204
public class SimpleSound : ImmediateAudioModule
{
	// Token: 0x060006CE RID: 1742 RVA: 0x0002C53D File Offset: 0x0002A73D
	public SimpleSound(AudioEventFilter filter, string sampleName, bool isImportant, float gain = 1f, float pan = -1f, string moduleName = "", float pitch = 1f)
		: base(filter, sampleName, isImportant, gain, pan, moduleName, pitch)
	{
	}

	// Token: 0x060006CF RID: 1743 RVA: 0x0002C550 File Offset: 0x0002A750
	protected override void AddEventListeners()
	{
		base.AddEventListeners();
		this.EventListener.Add(new Action<AudioEvent>(this.OnTipMouseUp), AudioEventType.TipTouchUp);
		this.EventListener.Add(new Action<AudioEvent>(this.OnScreenTransitionIn), UIEventType.ScreenTransitionIn, UIAudioProfile.None);
	}

	// Token: 0x060006D0 RID: 1744 RVA: 0x0002C5A0 File Offset: 0x0002A7A0
	public override void Deactivate()
	{
		base.Deactivate();
		if (this.loopSample != null)
		{
			this.loopSample.FadeOutAndStop(0.5);
			this.loopSample = null;
		}
	}

	// Token: 0x060006D1 RID: 1745 RVA: 0x0002C5CC File Offset: 0x0002A7CC
	protected override void OnAudioEvent(AudioEvent e)
	{
		if (this.moduleName == "ASSET LINE OPENED")
		{
			int index = e.Line.Index;
			this.pitch = 0.66f + ((index != -1) ? ((float)index / (float)(this.Environment.City.MaxLineCount - 1)) : 0f);
		}
		if (this.moduleName == "STATION SPAWN")
		{
			this.sampleName = "StationSpawn_" + e.StationType.ToString();
		}
		if (this.moduleName == "RADIAL STATION SELECT")
		{
			this.sampleName = "PeepAppears_" + e.StationType.ToString();
		}
		if (this.moduleName == "STATION WARNING")
		{
			if (this.warningSample != null && this.warningSample.Name == "ui_stationWarning")
			{
				this.warningSample.FadeOutAndStop(1.0);
				this.warningSample = null;
			}
			this.warningSample = AudioPlayer.PlayStatic(this.sampleName, this.isImportant, e.Pan, -1.0, this.gain, 1f, 0.0);
			return;
		}
		if (this.moduleName == "CLOCK CONTROLS")
		{
			UIAudioProfile uiaudioProfile = e.UIAudioProfile;
			if (uiaudioProfile != UIAudioProfile.Pause)
			{
				if (uiaudioProfile != UIAudioProfile.Play)
				{
					if (uiaudioProfile == UIAudioProfile.FastForward)
					{
						this.sampleName = "ui_clockFast";
					}
				}
				else
				{
					this.sampleName = "ui_clock" + ((AudioSystem.Instance.ActivePulseTimeScale.Scale > 1.99f) ? "Slow" : "Fast");
				}
			}
			else
			{
				this.sampleName = "ui_clockSlow";
			}
		}
		AudioPlayer.PlayStatic(this.sampleName, this.isImportant, (this.pan < 0f) ? e.Pan : this.pan, -1.0, this.gain, this.pitch, 0.0);
	}

	// Token: 0x060006D2 RID: 1746 RVA: 0x0002C7D7 File Offset: 0x0002A9D7
	private void OnTipMouseUp(AudioEvent e)
	{
		if (this.loopSample != null)
		{
			this.loopSample.FadeOutAndStop(1.0);
			this.loopSample = null;
		}
	}

	// Token: 0x060006D3 RID: 1747 RVA: 0x0002C7FC File Offset: 0x0002A9FC
	private void OnScreenTransitionIn(AudioEvent e)
	{
		if (this.moduleName == "TIP MOUSE DOWN" && this.loopSample != null)
		{
			this.loopSample.FadeOutAndStop(1.0);
			this.loopSample = null;
		}
	}

	// Token: 0x04000408 RID: 1032
	private AudioSample loopSample;

	// Token: 0x04000409 RID: 1033
	private AudioSample warningSample;
}
