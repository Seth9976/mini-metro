using System;

// Token: 0x020000DD RID: 221
public class LineCreated : Playback
{
	// Token: 0x06000769 RID: 1897 RVA: 0x0002F343 File Offset: 0x0002D543
	public LineCreated(AudioEventFilter filter, bool isImportant, float gain = 1f, double fadeTime = 1.0)
		: base(filter, isImportant)
	{
		this.fadeTime = fadeTime;
		this.gain = gain;
	}

	// Token: 0x0600076A RID: 1898 RVA: 0x0002F35C File Offset: 0x0002D55C
	protected override void OnPulse()
	{
		if (!base.GetEvents(1))
		{
			return;
		}
		this.e = this.audioEvents[0];
		this.audioEvents.Clear();
		if (this.e.LineIndex == -1)
		{
			return;
		}
		this.ClearLoop();
		if (this.e.LineChangeType == LineChangeType.Created)
		{
			this.loop = AudioPlayer.LoopStatic("LineCreated_" + base.GetCurrentNote(this.e.LineIndex, 0), base.IsImportant, this.e.Pan, this.time, this.fadeTime, this.gain * this.e.Gain, this.pitch);
		}
	}

	// Token: 0x0600076B RID: 1899 RVA: 0x0002F40F File Offset: 0x0002D60F
	private void ClearLoop()
	{
		if (this.loop != null)
		{
			this.loop.ElegantStop();
			this.loop = null;
		}
	}

	// Token: 0x0400046D RID: 1133
	private AudioSample loop;

	// Token: 0x0400046E RID: 1134
	private AudioEvent e;
}
