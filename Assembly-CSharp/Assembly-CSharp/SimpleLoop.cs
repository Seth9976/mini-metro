using System;
using UnityEngine;

// Token: 0x020000CB RID: 203
public class SimpleLoop : ImmediateAudioModule
{
	// Token: 0x060006CC RID: 1740 RVA: 0x0002C420 File Offset: 0x0002A620
	public SimpleLoop(AudioEventFilter filter, string sampleName, bool isImportant, int channels = 1, double fadeTime = 1.0, float gain = 1f, float pan = -1f, string moduleName = "", float pitch = 1f)
		: base(filter, sampleName, isImportant, gain, pan, moduleName, pitch)
	{
		this.channels = channels;
		this.fadeTime = fadeTime;
	}

	// Token: 0x060006CD RID: 1741 RVA: 0x0002C444 File Offset: 0x0002A644
	protected override void OnAudioEvent(AudioEvent audioEvent)
	{
		for (int i = 0; i < this.channels; i++)
		{
			AudioSample audioSample = AudioPlayer.LoopStatic(this.sampleName + ((this.channels == 2) ? ("_" + i.ToString()) : ""), this.isImportant, (this.channels == 2) ? ((float)i) : this.pan, -1.0, this.fadeTime, this.gain, Mathf.Approximately(this.pitch, 1f) ? global::UnityEngine.Random.Range(0.75f, 1.25f) : this.pitch);
			if (audioSample != null)
			{
				double num = ((audioEvent.Duration > 0f) ? ((double)audioEvent.Duration) : (this.fadeTime * 2.0));
				audioSample.ScheduleFadeOut(AudioSystem.Instance.DspTime + num / 2.0, this.fadeTime);
			}
		}
	}

	// Token: 0x04000406 RID: 1030
	private double fadeTime;

	// Token: 0x04000407 RID: 1031
	private int channels;
}
