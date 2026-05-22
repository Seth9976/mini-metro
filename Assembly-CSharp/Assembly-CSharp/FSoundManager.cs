using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200003D RID: 61
public class FSoundManager
{
	// Token: 0x06000211 RID: 529 RVA: 0x0000B5F8 File Offset: 0x000097F8
	public static void Init()
	{
		FSoundManager._gameObject = new GameObject("FSoundManager");
		FSoundManager._musicSource = FSoundManager._gameObject.AddComponent<AudioSource>();
		FSoundManager._soundSource = FSoundManager._gameObject.AddComponent<AudioSource>();
		FSoundManager._gameObject.AddComponent<AudioListener>();
		if (PlayerPrefs.HasKey("FSoundManager_IsAudioMuted"))
		{
			FSoundManager.isMuted = PlayerPrefs.GetInt("FSoundManager_IsAudioMuted") == 1;
		}
	}

	// Token: 0x06000212 RID: 530 RVA: 0x0000B65B File Offset: 0x0000985B
	public static void SetResourcePrefix(string prefix)
	{
		FSoundManager.resourcePrefix = prefix;
	}

	// Token: 0x06000213 RID: 531 RVA: 0x0000B664 File Offset: 0x00009864
	public static void PreloadSound(string resourceName)
	{
		string text = FSoundManager.resourcePrefix + resourceName;
		if (FSoundManager._soundClips.ContainsKey(text))
		{
			return;
		}
		AudioClip audioClip = Resources.Load(text) as AudioClip;
		if (audioClip == null)
		{
			Debug.Log("Couldn't find sound at: " + text);
			return;
		}
		FSoundManager._soundClips[text] = audioClip;
	}

	// Token: 0x06000214 RID: 532 RVA: 0x0000B6C0 File Offset: 0x000098C0
	public static void PlaySound(string resourceName, float volume)
	{
		if (FSoundManager._soundSource == null)
		{
			FSoundManager.Init();
		}
		string text = FSoundManager.resourcePrefix + resourceName;
		AudioClip audioClip;
		if (FSoundManager._soundClips.ContainsKey(text))
		{
			audioClip = FSoundManager._soundClips[text];
		}
		else
		{
			audioClip = Resources.Load(text) as AudioClip;
			if (audioClip == null)
			{
				Debug.Log("Couldn't find sound at: " + text);
				return;
			}
			FSoundManager._soundClips[text] = audioClip;
		}
		FSoundManager._soundSource.PlayOneShot(audioClip, volume);
	}

	// Token: 0x06000215 RID: 533 RVA: 0x0000B744 File Offset: 0x00009944
	public static void PlaySound(string resourceName)
	{
		FSoundManager.PlaySound(resourceName, 1f);
	}

	// Token: 0x06000216 RID: 534 RVA: 0x0000B751 File Offset: 0x00009951
	public static void PlayMusic(string resourceName, float volume)
	{
		FSoundManager.PlayMusic(resourceName, volume, true);
	}

	// Token: 0x06000217 RID: 535 RVA: 0x0000B75C File Offset: 0x0000995C
	public static void PlayMusic(string resourceName, float volume, bool shouldRestartIfSameSongIsAlreadyPlaying)
	{
		if (FSoundManager._musicSource == null)
		{
			FSoundManager.Init();
		}
		string text = FSoundManager.resourcePrefix + resourceName;
		if (FSoundManager._currentMusicClip != null)
		{
			if (FSoundManager._currentMusicPath == text)
			{
				if (shouldRestartIfSameSongIsAlreadyPlaying)
				{
					FSoundManager._musicSource.Stop();
					FSoundManager._musicSource.volume = volume;
					FSoundManager._musicSource.loop = true;
					FSoundManager._musicSource.Play();
				}
				return;
			}
			FSoundManager._musicSource.Stop();
			Resources.UnloadAsset(FSoundManager._currentMusicClip);
			FSoundManager._currentMusicClip = null;
			FSoundManager._currentMusicPath = "";
		}
		FSoundManager._currentMusicClip = Resources.Load(text) as AudioClip;
		if (FSoundManager._currentMusicClip == null)
		{
			Debug.Log("Error! Couldn't find music clip " + text);
			return;
		}
		FSoundManager._currentMusicPath = text;
		FSoundManager._musicSource.clip = FSoundManager._currentMusicClip;
		FSoundManager._musicSource.volume = volume;
		FSoundManager._musicSource.loop = true;
		FSoundManager._musicSource.Play();
	}

	// Token: 0x06000218 RID: 536 RVA: 0x0000B856 File Offset: 0x00009A56
	public static void PlayMusic(string resourceName)
	{
		FSoundManager.PlayMusic(resourceName, 1f);
	}

	// Token: 0x06000219 RID: 537 RVA: 0x0000B863 File Offset: 0x00009A63
	public static void StopMusic()
	{
		if (FSoundManager._musicSource != null)
		{
			FSoundManager._musicSource.Stop();
		}
	}

	// Token: 0x0600021A RID: 538 RVA: 0x0000B87C File Offset: 0x00009A7C
	public static void UnloadSound(string resourceName)
	{
		string text = FSoundManager.resourcePrefix + resourceName;
		if (FSoundManager._soundClips.ContainsKey(text))
		{
			Resources.UnloadAsset(FSoundManager._soundClips[text]);
			FSoundManager._soundClips.Remove(text);
		}
	}

	// Token: 0x0600021B RID: 539 RVA: 0x0000B8BE File Offset: 0x00009ABE
	public static void UnloadMusic()
	{
		if (FSoundManager._currentMusicClip != null)
		{
			Resources.UnloadAsset(FSoundManager._currentMusicClip);
			FSoundManager._currentMusicClip = null;
			FSoundManager._currentMusicPath = "";
		}
	}

	// Token: 0x0600021C RID: 540 RVA: 0x0000B8E8 File Offset: 0x00009AE8
	public static void UnloadAllSounds()
	{
		foreach (AudioClip audioClip in FSoundManager._soundClips.Values)
		{
			Resources.UnloadAsset(audioClip);
		}
		FSoundManager._soundClips.Clear();
	}

	// Token: 0x0600021D RID: 541 RVA: 0x0000B948 File Offset: 0x00009B48
	public static void UnloadAllSoundsAndMusic()
	{
		FSoundManager.UnloadAllSounds();
		FSoundManager.UnloadMusic();
	}

	// Token: 0x1700006E RID: 110
	// (get) Token: 0x0600021F RID: 543 RVA: 0x0000B978 File Offset: 0x00009B78
	// (set) Token: 0x0600021E RID: 542 RVA: 0x0000B954 File Offset: 0x00009B54
	public static float volume
	{
		get
		{
			return AudioListener.volume;
		}
		set
		{
			FSoundManager._volume = value;
			if (AudioListener.pause)
			{
				AudioListener.volume = 0f;
				return;
			}
			AudioListener.volume = FSoundManager._volume;
		}
	}

	// Token: 0x1700006F RID: 111
	// (get) Token: 0x06000221 RID: 545 RVA: 0x0000B9B4 File Offset: 0x00009BB4
	// (set) Token: 0x06000220 RID: 544 RVA: 0x0000B97F File Offset: 0x00009B7F
	public static bool isMuted
	{
		get
		{
			return AudioListener.pause;
		}
		set
		{
			AudioListener.pause = value;
			PlayerPrefs.SetInt("FSoundManager_IsAudioMuted", value ? 1 : 0);
			if (AudioListener.pause)
			{
				AudioListener.volume = 0f;
				return;
			}
			AudioListener.volume = FSoundManager._volume;
		}
	}

	// Token: 0x04000154 RID: 340
	public static string resourcePrefix = "Audio/";

	// Token: 0x04000155 RID: 341
	private static GameObject _gameObject;

	// Token: 0x04000156 RID: 342
	private static AudioSource _soundSource;

	// Token: 0x04000157 RID: 343
	private static AudioSource _musicSource;

	// Token: 0x04000158 RID: 344
	private static string _currentMusicPath = "";

	// Token: 0x04000159 RID: 345
	private static Dictionary<string, AudioClip> _soundClips = new Dictionary<string, AudioClip>();

	// Token: 0x0400015A RID: 346
	private static AudioClip _currentMusicClip = null;

	// Token: 0x0400015B RID: 347
	private static float _volume = 1f;
}
