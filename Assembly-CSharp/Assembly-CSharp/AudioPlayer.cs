using System;
using System.Collections.Generic;
using GAudio;
using Metro;
using UnityEngine;

// Token: 0x020000D7 RID: 215
public static class AudioPlayer
{
	// Token: 0x06000729 RID: 1833 RVA: 0x0002E44C File Offset: 0x0002C64C
	public static AudioSample PlayStatic(string sampleName, bool isImportant, float pan, double dspTime = -1.0, float gain = 1f, float pitch = 1f, double fadeTime = 0.0)
	{
		AudioSample sample = AudioPlayer.GetSample(sampleName, isImportant);
		if (sample == null)
		{
			return null;
		}
		sample.FixedPan = AudioPlayer.IsAlpha(pan);
		sample.FadesIn = fadeTime > 0.0;
		sample.FadeInDuration = fadeTime;
		return AudioPlayer.PlaySample(sample, dspTime, AudioPlayer.IsAlpha(gain), pitch);
	}

	// Token: 0x0600072A RID: 1834 RVA: 0x0002E4A0 File Offset: 0x0002C6A0
	public static AudioSample PlayDynamic(string sampleName, bool isImportant, GATDynamicPanInfo pan, double dspTime = -1.0, float gain = 1f, float pitch = 1f, double fadeTime = 0.0)
	{
		AudioSample sample = AudioPlayer.GetSample(sampleName, isImportant);
		if (sample == null)
		{
			return null;
		}
		sample.DynamicPan = pan;
		sample.FadesIn = fadeTime > 0.0;
		sample.FadeInDuration = fadeTime;
		return AudioPlayer.PlaySample(sample, dspTime, AudioPlayer.IsAlpha(gain), pitch);
	}

	// Token: 0x0600072B RID: 1835 RVA: 0x0002E4EC File Offset: 0x0002C6EC
	public static AudioSample LoopStatic(string sampleName, bool isImportant, float pan, double dspTime, double fadeTime, float gain = 1f, float pitch = 1f)
	{
		AudioSample sample = AudioPlayer.GetSample(sampleName, isImportant);
		if (sample == null)
		{
			return null;
		}
		sample.FixedPan = AudioPlayer.IsAlpha(pan);
		return AudioPlayer.LoopSample(sample, dspTime, fadeTime, gain, pitch);
	}

	// Token: 0x0600072C RID: 1836 RVA: 0x0002E520 File Offset: 0x0002C720
	public static AudioSample LoopDynamic(string sampleName, bool isImportant, GATDynamicPanInfo pan, double dspTime, double fadeTime, float gain = 1f, float pitch = 1f)
	{
		AudioSample sample = AudioPlayer.GetSample(sampleName, isImportant);
		if (sample == null)
		{
			return null;
		}
		sample.DynamicPan = pan;
		return AudioPlayer.LoopSample(sample, dspTime, fadeTime, gain, pitch);
	}

	// Token: 0x0600072D RID: 1837 RVA: 0x0002E54E File Offset: 0x0002C74E
	private static AudioSample LoopSample(AudioSample sample, double dspTime, double fadeTime, float gain, float pitch)
	{
		sample.IsLooping = true;
		sample.FadesIn = fadeTime > 0.0;
		sample.FadeInDuration = fadeTime;
		return AudioPlayer.PlaySample(sample, dspTime, AudioPlayer.IsAlpha(gain), pitch);
	}

	// Token: 0x0600072E RID: 1838 RVA: 0x0002E57F File Offset: 0x0002C77F
	private static AudioSample PlaySample(AudioSample sample, double dspTime, float gain, float pitch)
	{
		if (Mathf.Approximately(0f, gain))
		{
			return null;
		}
		sample.Pitch = pitch;
		if (dspTime < 0.0)
		{
			sample.PlayPanned(gain);
		}
		else
		{
			sample.PlayScheduled(dspTime, gain);
		}
		return sample;
	}

	// Token: 0x0600072F RID: 1839 RVA: 0x0002E5B8 File Offset: 0x0002C7B8
	private static AudioSample GetSample(string sampleName, bool isImportant)
	{
		if (!Profile.Instance.IsAudioOn)
		{
			return null;
		}
		if (!isImportant && Profile.Instance.IsAudioMinimal)
		{
			return null;
		}
		AudioSample audioSample;
		try
		{
			AudioSample sample = AudioSystem.Instance.GetSample(AudioSystem.Instance.Database.GetSampleData(sampleName).GATData);
			sample.Name = sampleName;
			audioSample = sample;
		}
		catch (KeyNotFoundException)
		{
			global::Metro.Debug.LogWarning("The sample '{0}' has a name that cannot be found. Is the sample stereo instead of mono?", new object[] { sampleName });
			audioSample = null;
		}
		catch (NullReferenceException)
		{
			global::Metro.Debug.LogWarning("The sample '{0}' is null.", new object[] { sampleName });
			audioSample = null;
		}
		return audioSample;
	}

	// Token: 0x06000730 RID: 1840 RVA: 0x0002E660 File Offset: 0x0002C860
	private static float IsAlpha(float value)
	{
		if (value < 0f || value > 1f)
		{
			global::Metro.Debug.LogWarning("WARNING. Gain or Pan is {0}.", new object[] { value });
		}
		return Mathf.Clamp01(value);
	}
}
