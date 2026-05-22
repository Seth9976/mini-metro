using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GAudio
{
	// Token: 0x02000480 RID: 1152
	public class GATAudioInit : MonoBehaviour
	{
		// Token: 0x06002E15 RID: 11797 RVA: 0x0010A45C File Offset: 0x0010865C
		private void Awake()
		{
			if (GATAudioInit.__uniqueInstance != null)
			{
				Debug.LogError("Only one GATAudioInit should exist!");
				global::UnityEngine.Object.Destroy(this);
				return;
			}
			GATAudioInit.__uniqueInstance = this;
			RuntimePlatform platform = Application.platform;
			GATAudioInit.PlatformSettings platformSettings = null;
			foreach (GATAudioInit.PlatformSettings platformSettings2 in this.platformSettings)
			{
				if (platformSettings2.platform == platform)
				{
					platformSettings = platformSettings2;
					break;
				}
			}
			if (platformSettings == null)
			{
				return;
			}
			if (AudioSettings.outputSampleRate != platformSettings.sampleRate)
			{
				Debug.LogWarning("GATAudioInit's sample rate setting is obsolete in Unity 5. Target platform samplerate can be configured in project settings.");
			}
		}

		// Token: 0x06002E16 RID: 11798 RVA: 0x0010A4D9 File Offset: 0x001086D9
		private IEnumerator Start()
		{
			if (this.requestMic)
			{
				yield return Application.RequestUserAuthorization(UserAuthorization.Microphone);
				if (Application.HasUserAuthorization(UserAuthorization.Microphone))
				{
					SceneManager.LoadScene(this.levelToLoad);
				}
			}
			else
			{
				SceneManager.LoadScene(this.levelToLoad);
			}
			yield break;
		}

		// Token: 0x04001EA3 RID: 7843
		public GATAudioInit.PlatformSettings[] platformSettings;

		// Token: 0x04001EA4 RID: 7844
		public int levelToLoad = 1;

		// Token: 0x04001EA5 RID: 7845
		public bool requestMic;

		// Token: 0x04001EA6 RID: 7846
		private static GATAudioInit __uniqueInstance;

		// Token: 0x02000481 RID: 1153
		[Serializable]
		public class PlatformSettings
		{
			// Token: 0x04001EA7 RID: 7847
			public RuntimePlatform platform;

			// Token: 0x04001EA8 RID: 7848
			public int sampleRate;
		}
	}
}
