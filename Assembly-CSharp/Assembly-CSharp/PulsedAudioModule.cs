using System;
using GAudio;
using Metro;

// Token: 0x020000D8 RID: 216
public class PulsedAudioModule : AGATPulseClient, IAudioModule
{
	// Token: 0x1700018F RID: 399
	// (get) Token: 0x06000731 RID: 1841 RVA: 0x0002E691 File Offset: 0x0002C891
	// (set) Token: 0x06000732 RID: 1842 RVA: 0x0002E699 File Offset: 0x0002C899
	public Playback Playback { get; set; }

	// Token: 0x06000733 RID: 1843 RVA: 0x0002E6A2 File Offset: 0x0002C8A2
	public void Activate(AudioEnvironment environment)
	{
		if (this.isActive)
		{
			Debug.Assert(false);
			return;
		}
		this.isActive = true;
		base.SubscribeToPulseIfNeeded();
		if (this.Playback != null)
		{
			this.Playback.Activate(environment);
		}
		this.Reset();
	}

	// Token: 0x06000734 RID: 1844 RVA: 0x0002E6DA File Offset: 0x0002C8DA
	public void Deactivate()
	{
		if (!this.isActive)
		{
			Debug.Assert(false);
			return;
		}
		this.isActive = false;
		base.UnsubscribeToPulse();
		if (this.Playback != null)
		{
			this.Playback.Deactivate();
		}
	}

	// Token: 0x06000735 RID: 1845 RVA: 0x0002E70B File Offset: 0x0002C90B
	public void Reset()
	{
		if (this.Playback != null)
		{
			this.Playback.Reset();
		}
	}

	// Token: 0x06000736 RID: 1846 RVA: 0x0002E720 File Offset: 0x0002C920
	public void Pause()
	{
		if (this.Playback != null)
		{
			this.Playback.Pause();
		}
	}

	// Token: 0x06000737 RID: 1847 RVA: 0x0002E735 File Offset: 0x0002C935
	public void UpdateModule()
	{
		if (this.Playback != null)
		{
			this.Playback.Update();
		}
	}

	// Token: 0x06000738 RID: 1848 RVA: 0x0002E74A File Offset: 0x0002C94A
	public override void OnPulse(IGATPulseInfo pulseInfo)
	{
		if (!this._subscribedSteps[pulseInfo.StepIndex])
		{
			return;
		}
		if (this.Playback != null)
		{
			this.Playback.OnGATPulse(pulseInfo, this.lastPulseTime);
		}
		this.lastPulseTime = AudioSystem.Instance.DspTime;
	}

	// Token: 0x06000739 RID: 1849 RVA: 0x0002E786 File Offset: 0x0002C986
	protected override bool CanSubscribeToPulse()
	{
		return base.CanSubscribeToPulse() && AudioSystem.Instance.Database.DefaultSampleBank != null && this.isActive;
	}

	// Token: 0x0400044D RID: 1101
	public bool isActive;

	// Token: 0x0400044F RID: 1103
	private double lastPulseTime;
}
