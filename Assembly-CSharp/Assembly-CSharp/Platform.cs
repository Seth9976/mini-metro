using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Metro;
using UI;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x020002E0 RID: 736
public class Platform
{
	// Token: 0x170007B0 RID: 1968
	// (get) Token: 0x06001F04 RID: 7940 RVA: 0x000CDB4D File Offset: 0x000CBD4D
	// (set) Token: 0x06001F03 RID: 7939 RVA: 0x000CDB44 File Offset: 0x000CBD44
	public string Id { get; protected set; }

	// Token: 0x170007B1 RID: 1969
	// (get) Token: 0x06001F06 RID: 7942 RVA: 0x000CDB5E File Offset: 0x000CBD5E
	// (set) Token: 0x06001F05 RID: 7941 RVA: 0x000CDB55 File Offset: 0x000CBD55
	public string HistogramPlatformId { get; protected set; }

	// Token: 0x1400001D RID: 29
	// (add) Token: 0x06001F07 RID: 7943 RVA: 0x000CDB68 File Offset: 0x000CBD68
	// (remove) Token: 0x06001F08 RID: 7944 RVA: 0x000CDBA0 File Offset: 0x000CBDA0
	public event Platform.PlatformEventDelegate SignalConnectionChange;

	// Token: 0x1400001E RID: 30
	// (add) Token: 0x06001F09 RID: 7945 RVA: 0x000CDBD8 File Offset: 0x000CBDD8
	// (remove) Token: 0x06001F0A RID: 7946 RVA: 0x000CDC10 File Offset: 0x000CBE10
	public event Platform.PlatformEventDelegate SignalAaAsyncFunctionStart;

	// Token: 0x1400001F RID: 31
	// (add) Token: 0x06001F0B RID: 7947 RVA: 0x000CDC48 File Offset: 0x000CBE48
	// (remove) Token: 0x06001F0C RID: 7948 RVA: 0x000CDC80 File Offset: 0x000CBE80
	public event Platform.PlatformEventDelegate SignalAaAsyncFunctionEnd;

	// Token: 0x14000020 RID: 32
	// (add) Token: 0x06001F0D RID: 7949 RVA: 0x000CDCB8 File Offset: 0x000CBEB8
	// (remove) Token: 0x06001F0E RID: 7950 RVA: 0x000CDCF0 File Offset: 0x000CBEF0
	public event Platform.PlatformEventDelegate SignalAaTimeLimitReached;

	// Token: 0x14000021 RID: 33
	// (add) Token: 0x06001F0F RID: 7951 RVA: 0x000CDD28 File Offset: 0x000CBF28
	// (remove) Token: 0x06001F10 RID: 7952 RVA: 0x000CDD60 File Offset: 0x000CBF60
	public event Platform.PlatformEventDelegate SignalAaProfileCreated;

	// Token: 0x14000022 RID: 34
	// (add) Token: 0x06001F11 RID: 7953 RVA: 0x000CDD98 File Offset: 0x000CBF98
	// (remove) Token: 0x06001F12 RID: 7954 RVA: 0x000CDDD0 File Offset: 0x000CBFD0
	public event Platform.PlatformEventDelegate SignalAaProfileLogin;

	// Token: 0x14000023 RID: 35
	// (add) Token: 0x06001F13 RID: 7955 RVA: 0x000CDE08 File Offset: 0x000CC008
	// (remove) Token: 0x06001F14 RID: 7956 RVA: 0x000CDE40 File Offset: 0x000CC040
	public event Platform.PlatformEventDelegate SignalAaProfileEdit;

	// Token: 0x14000024 RID: 36
	// (add) Token: 0x06001F15 RID: 7957 RVA: 0x000CDE78 File Offset: 0x000CC078
	// (remove) Token: 0x06001F16 RID: 7958 RVA: 0x000CDEB0 File Offset: 0x000CC0B0
	public event Platform.PlatformStatusChangeDelegate SignalStatusChange;

	// Token: 0x14000025 RID: 37
	// (add) Token: 0x06001F17 RID: 7959 RVA: 0x000CDEE8 File Offset: 0x000CC0E8
	// (remove) Token: 0x06001F18 RID: 7960 RVA: 0x000CDF20 File Offset: 0x000CC120
	public event Platform.InternetConnectivityChangeDelegate SignalInternetConnectivityChange;

	// Token: 0x06001F19 RID: 7961 RVA: 0x0000F230 File Offset: 0x0000D430
	public virtual bool Start()
	{
		return true;
	}

	// Token: 0x06001F1A RID: 7962 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void Stop()
	{
	}

	// Token: 0x06001F1B RID: 7963 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void Update()
	{
	}

	// Token: 0x170007B2 RID: 1970
	// (get) Token: 0x06001F1C RID: 7964 RVA: 0x0000F230 File Offset: 0x0000D430
	public virtual bool CanGameStart
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170007B3 RID: 1971
	// (get) Token: 0x06001F1D RID: 7965 RVA: 0x0000F230 File Offset: 0x0000D430
	public virtual bool CanStop
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170007B4 RID: 1972
	// (get) Token: 0x06001F1E RID: 7966 RVA: 0x000CDF55 File Offset: 0x000CC155
	// (set) Token: 0x06001F1F RID: 7967 RVA: 0x000CDF5D File Offset: 0x000CC15D
	public string StatusMessage
	{
		get
		{
			return this.statusMessage;
		}
		protected set
		{
			if (this.statusMessage == value)
			{
				return;
			}
			this.statusMessage = value;
			if (this.SignalStatusChange != null)
			{
				this.SignalStatusChange(this, this.statusMessage);
			}
		}
	}

	// Token: 0x170007B5 RID: 1973
	// (get) Token: 0x06001F20 RID: 7968 RVA: 0x000CDF90 File Offset: 0x000CC190
	public virtual string LocaleId
	{
		get
		{
			string defaultLocaleId = this.DefaultLocaleId;
			string text = defaultLocaleId;
			switch (Application.systemLanguage)
			{
			case SystemLanguage.Arabic:
				text = "ar";
				break;
			case SystemLanguage.Belarusian:
				text = "be";
				break;
			case SystemLanguage.Bulgarian:
				text = "bg";
				break;
			case SystemLanguage.Catalan:
				text = "ca";
				break;
			case SystemLanguage.Chinese:
				text = "zh_CN";
				break;
			case SystemLanguage.Czech:
				text = "cs";
				break;
			case SystemLanguage.Danish:
				text = "da";
				break;
			case SystemLanguage.Dutch:
				text = "nl";
				break;
			case SystemLanguage.English:
				text = "en_US";
				break;
			case SystemLanguage.Finnish:
				text = "fi";
				break;
			case SystemLanguage.French:
				text = "fr";
				break;
			case SystemLanguage.German:
				text = "de";
				break;
			case SystemLanguage.Greek:
				text = "el";
				break;
			case SystemLanguage.Hebrew:
				text = "he";
				break;
			case SystemLanguage.Hungarian:
				text = "hu";
				break;
			case SystemLanguage.Indonesian:
				text = "id";
				break;
			case SystemLanguage.Italian:
				text = "it";
				break;
			case SystemLanguage.Japanese:
				text = "ja";
				break;
			case SystemLanguage.Korean:
				text = "ko";
				break;
			case SystemLanguage.Norwegian:
				text = "no";
				break;
			case SystemLanguage.Polish:
				text = "pl";
				break;
			case SystemLanguage.Portuguese:
				text = "pt_BR";
				break;
			case SystemLanguage.Romanian:
				text = "ro";
				break;
			case SystemLanguage.Russian:
				text = "ru";
				break;
			case SystemLanguage.Slovak:
				text = "sk";
				break;
			case SystemLanguage.Slovenian:
				text = "sl";
				break;
			case SystemLanguage.Spanish:
				text = "es_ES";
				break;
			case SystemLanguage.Swedish:
				text = "sv_SE";
				break;
			case SystemLanguage.Thai:
				text = "th";
				break;
			case SystemLanguage.Turkish:
				text = "tr";
				break;
			case SystemLanguage.Ukrainian:
				text = "uk";
				break;
			case SystemLanguage.ChineseSimplified:
				text = "zh_CN";
				break;
			case SystemLanguage.ChineseTraditional:
				text = "zh_TW";
				break;
			}
			if (!LocaleDatabase.Instance.IsLocaleSelectable(text))
			{
				text = defaultLocaleId;
			}
			return text;
		}
	}

	// Token: 0x170007B6 RID: 1974
	// (get) Token: 0x06001F21 RID: 7969 RVA: 0x000CC715 File Offset: 0x000CA915
	protected virtual string DefaultLocaleId
	{
		get
		{
			return "en_US";
		}
	}

	// Token: 0x06001F22 RID: 7970 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void AddInterfaceToOptionsScreen(Panel optionsPanel)
	{
	}

	// Token: 0x06001F23 RID: 7971 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void AddLoginInterfaceToLeaderboard(Panel leaderboardPanel)
	{
	}

	// Token: 0x06001F24 RID: 7972 RVA: 0x000CE1A3 File Offset: 0x000CC3A3
	public void SetRichPresenceString(string location, bool isLocationTranslated = true, string mode = "", int score = 0)
	{
		if (location.ToLower() == "mini_metro")
		{
			location = "london";
		}
		this.SetRichPresence(location, isLocationTranslated, mode, score);
	}

	// Token: 0x06001F25 RID: 7973 RVA: 0x00004B87 File Offset: 0x00002D87
	protected virtual void SetRichPresence(string location, bool isLocationTranslated, string mode = "", int score = 0)
	{
	}

	// Token: 0x170007B7 RID: 1975
	// (get) Token: 0x06001F26 RID: 7974 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool HasOverlay
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170007B8 RID: 1976
	// (get) Token: 0x06001F27 RID: 7975 RVA: 0x0000F230 File Offset: 0x0000D430
	public virtual bool HasSocialLeaderboard
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170007B9 RID: 1977
	// (get) Token: 0x06001F28 RID: 7976 RVA: 0x0000F230 File Offset: 0x0000D430
	public virtual bool HasPersistentLeaderboard
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170007BA RID: 1978
	// (get) Token: 0x06001F29 RID: 7977 RVA: 0x0000F230 File Offset: 0x0000D430
	public virtual bool HasDailyLeaderboard
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170007BB RID: 1979
	// (get) Token: 0x06001F2A RID: 7978 RVA: 0x0000F230 File Offset: 0x0000D430
	public virtual bool HasSurroundingDailyLeaderboard
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170007BC RID: 1980
	// (get) Token: 0x06001F2B RID: 7979 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool ShowPersistentLeaderboardsNatively
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170007BD RID: 1981
	// (get) Token: 0x06001F2C RID: 7980 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool MustStartWeekOnMonday
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170007BE RID: 1982
	// (get) Token: 0x06001F2D RID: 7981 RVA: 0x0000F230 File Offset: 0x0000D430
	public virtual bool HasHistogram
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170007BF RID: 1983
	// (get) Token: 0x06001F2E RID: 7982 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool UseHistogramEntryCount
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06001F2F RID: 7983 RVA: 0x000CE1C9 File Offset: 0x000CC3C9
	public virtual string GetLeaderboardServiceId(Leaderboard leaderboard)
	{
		return this.Id;
	}

	// Token: 0x170007C0 RID: 1984
	// (get) Token: 0x06001F30 RID: 7984 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool HasGameCenterChallenges
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06001F31 RID: 7985 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool UploadScore(Leaderboard leaderboard, int score, int dayCount, bool force = false)
	{
		return false;
	}

	// Token: 0x06001F32 RID: 7986 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool DownloadScores(Leaderboard leaderboard, bool lowPriority = false)
	{
		return false;
	}

	// Token: 0x06001F33 RID: 7987 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool IsLeaderboardDownloading(Leaderboard leaderboard)
	{
		return false;
	}

	// Token: 0x170007C1 RID: 1985
	// (get) Token: 0x06001F34 RID: 7988 RVA: 0x000CE1D1 File Offset: 0x000CC3D1
	// (set) Token: 0x06001F35 RID: 7989 RVA: 0x000CE1D9 File Offset: 0x000CC3D9
	public PlatformLeaderboardState LeaderboardState
	{
		get
		{
			return this.leaderboardState;
		}
		protected set
		{
			if (value != this.leaderboardState)
			{
				this.leaderboardState = value;
				global::Metro.Debug.Log("Platform: LeaderboardState = {0}.", new object[] { this.leaderboardState });
				this.OnConnectionChange();
			}
		}
	}

	// Token: 0x06001F36 RID: 7990 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool ShowLeaderboardUI(Leaderboard leaderboard)
	{
		return false;
	}

	// Token: 0x06001F37 RID: 7991 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void ShowAchievementsUI()
	{
	}

	// Token: 0x06001F38 RID: 7992 RVA: 0x0000F230 File Offset: 0x0000D430
	public virtual bool CompleteAchievement(Achievement achievement, bool showNotification)
	{
		return true;
	}

	// Token: 0x06001F39 RID: 7993 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool IsAchievementCompleted(AchievementDefinition achievement)
	{
		return false;
	}

	// Token: 0x06001F3A RID: 7994 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool WriteProfileToCloud(byte[] profileData)
	{
		return false;
	}

	// Token: 0x06001F3B RID: 7995 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool WriteGameArchiveToCloud(byte[] archiveData)
	{
		return false;
	}

	// Token: 0x06001F3C RID: 7996 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool DeleteGameArchiveFromCloud(string deviceId)
	{
		return false;
	}

	// Token: 0x170007C2 RID: 1986
	// (get) Token: 0x06001F3D RID: 7997 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool CanStoreArchivesInCloud
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170007C3 RID: 1987
	// (get) Token: 0x06001F3E RID: 7998 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool CanResumeForeignArchives
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170007C4 RID: 1988
	// (get) Token: 0x06001F3F RID: 7999 RVA: 0x00003D18 File Offset: 0x00001F18
	// (set) Token: 0x06001F40 RID: 8000 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual bool IsIdleTimerDisabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	// Token: 0x170007C5 RID: 1989
	// (get) Token: 0x06001F41 RID: 8001 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual Platform.StoreRatingType PlatformStoreRatingType
	{
		get
		{
			return Platform.StoreRatingType.OptInRating;
		}
	}

	// Token: 0x06001F42 RID: 8002 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void ShowAutomaticRatingDialogIfApplicable()
	{
	}

	// Token: 0x06001F43 RID: 8003 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void PrepareHapticEngine()
	{
	}

	// Token: 0x170007C6 RID: 1990
	// (get) Token: 0x06001F44 RID: 8004 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool HasHapticEngine
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06001F45 RID: 8005 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void TriggerHapticEvent(Platform.HapticEventType eventType)
	{
	}

	// Token: 0x06001F46 RID: 8006 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void ReleaseHapticEngine()
	{
	}

	// Token: 0x170007C7 RID: 1991
	// (get) Token: 0x06001F47 RID: 8007 RVA: 0x000CE20F File Offset: 0x000CC40F
	public virtual float SafeAreaHeight
	{
		get
		{
			return Futile.screen.height;
		}
	}

	// Token: 0x06001F48 RID: 8008 RVA: 0x000CE21B File Offset: 0x000CC41B
	public virtual Vector2 GetSafeAreaOffset(CardinalDirection anchorDirection)
	{
		return Vector2.zero;
	}

	// Token: 0x06001F49 RID: 8009 RVA: 0x000CE222 File Offset: 0x000CC422
	public virtual float GetMaximumAspectRatio()
	{
		return -1f;
	}

	// Token: 0x06001F4A RID: 8010 RVA: 0x000CE22C File Offset: 0x000CC42C
	public void RetroactivelyAwardScoreAchievements()
	{
		Profile profile = Profile.Instance;
		for (int i = 0; i < AchievementDatabase.Instance.Count; i++)
		{
			AchievementDefinition achievementDefinition = AchievementDatabase.Instance[i];
			if (!achievementDefinition.HasRestrictions && achievementDefinition.Type == AchievementType.Score)
			{
				int maxTrips = profile.GetCityProfile(achievementDefinition.CityId).GetStatistics(GameMode.CLASSIC).MaxTrips;
				if (!profile.IsAchievementCompleted(achievementDefinition.Id, false) && maxTrips >= achievementDefinition.Score)
				{
					profile.CompleteAchievement(achievementDefinition.Id, true, false);
				}
			}
		}
	}

	// Token: 0x06001F4B RID: 8011 RVA: 0x000CE2B0 File Offset: 0x000CC4B0
	public void SyncAchievements()
	{
		Profile profile = Profile.Instance;
		if (profile.IsIgnoringPlatform)
		{
			return;
		}
		for (int i = 0; i < AchievementDatabase.Instance.Count; i++)
		{
			AchievementDefinition achievementDefinition = AchievementDatabase.Instance[i];
			bool flag = profile.IsAchievementCompleted(achievementDefinition.Id, true);
			bool flag2 = this.IsAchievementCompleted(achievementDefinition);
			if (flag != flag2)
			{
				profile.GetOrCreateAchievement(achievementDefinition.Id).IsAwardedOnPlatform = flag2;
				Profile.Instance.CompleteAchievement(achievementDefinition.Id, false, true);
			}
		}
		Main.Instance.HandleProfileChanged();
	}

	// Token: 0x06001F4C RID: 8012 RVA: 0x000CE334 File Offset: 0x000CC534
	public void SyncHighScores()
	{
		CityDatabase cityDatabase = CityDatabase.Instance;
		for (int i = 0; i < cityDatabase.Count; i++)
		{
			CityDefinition cityDefinition = cityDatabase[i];
			if (!cityDefinition.IsDisabled)
			{
				CityProfile cityProfile = Profile.Instance.GetCityProfile(cityDefinition.Id);
				for (int j = 0; j < 4; j++)
				{
					GameMode gameMode = (GameMode)j;
					int maxTrips = cityProfile.GetStatistics(gameMode).MaxTrips;
					Leaderboard leaderboard = cityDefinition.GetLeaderboard(gameMode);
					if (cityDefinition.IsUnlocked(gameMode) && leaderboard != null && maxTrips == 0)
					{
						leaderboard.DownloadScores(true);
					}
				}
			}
		}
	}

	// Token: 0x06001F4D RID: 8013 RVA: 0x000CE3C4 File Offset: 0x000CC5C4
	public virtual bool SaveScreenshot(Texture2D screenshot, CityDefinition city, string tag)
	{
		string uniqueImagePath = Profile.GetUniqueImagePath(tag + ".png");
		global::Metro.Debug.Log("Saving screenshot to {0}.", new object[] { uniqueImagePath });
		if (string.IsNullOrEmpty(uniqueImagePath))
		{
			global::Metro.Debug.Log("Couldn't find a path to save the screenshot to.");
			return false;
		}
		byte[] array = screenshot.EncodeToPNG();
		bool flag;
		try
		{
			using (FileStream fileStream = File.Open(uniqueImagePath, FileMode.Create))
			{
				if (fileStream == null)
				{
					flag = false;
				}
				else
				{
					using (BinaryWriter binaryWriter = new BinaryWriter(fileStream))
					{
						if (binaryWriter == null)
						{
							flag = false;
						}
						else
						{
							binaryWriter.Write(array);
							flag = true;
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			global::Metro.Debug.Log("Failed to save screenshot.");
			global::Metro.Debug.Log(ex.ToString());
			flag = false;
		}
		return flag;
	}

	// Token: 0x170007C8 RID: 1992
	// (get) Token: 0x06001F4E RID: 8014 RVA: 0x000CE494 File Offset: 0x000CC694
	public virtual LocalizedString ScreenshotMessage
	{
		get
		{
			return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.SCREENSHOT_SAVED_TO_DESKTOP);
		}
	}

	// Token: 0x06001F4F RID: 8015 RVA: 0x000CE4B0 File Offset: 0x000CC6B0
	public virtual bool SaveGIF(byte[] gifData, string tag)
	{
		string uniqueImagePath = Profile.GetUniqueImagePath(tag + ".gif");
		global::Metro.Debug.Log("Saving GIF to {0}.", new object[] { uniqueImagePath });
		bool flag;
		try
		{
			using (FileStream fileStream = File.Open(uniqueImagePath, FileMode.Create))
			{
				if (fileStream == null)
				{
					flag = false;
				}
				else
				{
					fileStream.Write(gifData, 0, gifData.Length);
					fileStream.Close();
					flag = true;
				}
			}
		}
		catch (Exception ex)
		{
			global::Metro.Debug.Log("Failed to save GIF.");
			global::Metro.Debug.Log(ex.ToString());
			flag = false;
		}
		return flag;
	}

	// Token: 0x170007C9 RID: 1993
	// (get) Token: 0x06001F50 RID: 8016 RVA: 0x000CE548 File Offset: 0x000CC748
	public virtual LocalizedString GIFMessage
	{
		get
		{
			return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.ANIMATED_GIF_SAVED_TO_DESKTOP);
		}
	}

	// Token: 0x170007CA RID: 1994
	// (get) Token: 0x06001F51 RID: 8017 RVA: 0x0000F230 File Offset: 0x0000D430
	public virtual bool HasInternetConnection
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170007CB RID: 1995
	// (get) Token: 0x06001F52 RID: 8018 RVA: 0x000CE563 File Offset: 0x000CC763
	// (set) Token: 0x06001F53 RID: 8019 RVA: 0x000CE56B File Offset: 0x000CC76B
	public string RateURL { get; protected set; }

	// Token: 0x06001F54 RID: 8020 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void OnActiveChange(bool isActive)
	{
	}

	// Token: 0x06001F55 RID: 8021 RVA: 0x000CE574 File Offset: 0x000CC774
	public Platform()
	{
		Platform.instance = this;
	}

	// Token: 0x170007CC RID: 1996
	// (get) Token: 0x06001F56 RID: 8022 RVA: 0x000CE582 File Offset: 0x000CC782
	public static Platform Instance
	{
		get
		{
			return Platform.instance;
		}
	}

	// Token: 0x06001F57 RID: 8023 RVA: 0x000CE589 File Offset: 0x000CC789
	protected void OnConnectionChange()
	{
		if (this.SignalConnectionChange != null)
		{
			this.SignalConnectionChange(this);
		}
	}

	// Token: 0x06001F58 RID: 8024 RVA: 0x000CE59F File Offset: 0x000CC79F
	protected void OnInternetConnectivityChange(bool hasInternetConnectivity)
	{
		if (this.SignalInternetConnectivityChange != null)
		{
			this.SignalInternetConnectivityChange(this, hasInternetConnectivity);
		}
	}

	// Token: 0x06001F59 RID: 8025 RVA: 0x000CE5B8 File Offset: 0x000CC7B8
	public void AttemptCreateNewProfile()
	{
		AaProfileData aaProfileData = new AaProfileData(Guid.NewGuid().ToString());
		Profile.Instance.SelectAaProfile(aaProfileData);
	}

	// Token: 0x06001F5A RID: 8026 RVA: 0x000CE5E9 File Offset: 0x000CC7E9
	public virtual void OnAntiAddictionProfileLogin(string aaProfileId)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06001F5B RID: 8027 RVA: 0x000CE5E9 File Offset: 0x000CC7E9
	public virtual void AntiAddictionLogout()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06001F5C RID: 8028 RVA: 0x000CE5F0 File Offset: 0x000CC7F0
	protected void OnAaAsyncFunctionStart()
	{
		if (this.SignalAaAsyncFunctionStart != null)
		{
			this.SignalAaAsyncFunctionStart(this);
		}
	}

	// Token: 0x06001F5D RID: 8029 RVA: 0x000CE606 File Offset: 0x000CC806
	protected void OnAaAsyncFunctionEnd()
	{
		if (this.SignalAaAsyncFunctionEnd != null)
		{
			this.SignalAaAsyncFunctionEnd(this);
		}
	}

	// Token: 0x06001F5E RID: 8030 RVA: 0x000CE61C File Offset: 0x000CC81C
	protected void OnAaTimeLimitReached()
	{
		if (this.SignalAaTimeLimitReached != null)
		{
			this.SignalAaTimeLimitReached(this);
		}
	}

	// Token: 0x06001F5F RID: 8031 RVA: 0x000CE632 File Offset: 0x000CC832
	protected void OnAaProfileCreated()
	{
		if (this.SignalAaProfileCreated != null)
		{
			this.SignalAaProfileCreated(this);
		}
	}

	// Token: 0x06001F60 RID: 8032 RVA: 0x000CE648 File Offset: 0x000CC848
	protected void OnAaProfileLogin()
	{
		if (this.SignalAaProfileLogin != null)
		{
			this.SignalAaProfileLogin(this);
		}
	}

	// Token: 0x06001F61 RID: 8033 RVA: 0x000CE65E File Offset: 0x000CC85E
	protected void OnAaProfileEdit()
	{
		if (this.SignalAaProfileEdit != null)
		{
			this.SignalAaProfileEdit(this);
		}
	}

	// Token: 0x06001F62 RID: 8034 RVA: 0x000CE674 File Offset: 0x000CC874
	protected void CheckForNewVersion(string token, string updateUrl)
	{
		if (global::Version.Timestamp == 0UL)
		{
			return;
		}
		Main.Instance.StartCoroutine(this.GetLatestVersion(token, updateUrl));
	}

	// Token: 0x06001F63 RID: 8035 RVA: 0x000CE694 File Offset: 0x000CC894
	protected Platform.PlayerScoreSyncResult SyncPlayerScore(Leaderboard leaderboard, bool trustLocalScore = true)
	{
		if (Profile.Instance.IsIgnoringPlatform)
		{
			return Platform.PlayerScoreSyncResult.AlreadySynced;
		}
		string text = (leaderboard.IsDailyChallenge ? leaderboard.DailyChallengeId : leaderboard.CityId);
		global::Metro.Debug.Log("Platform: SyncPlayerScore for {0}, trusting local score? {1}", new object[] { text, trustLocalScore });
		int num = -1;
		int num2 = -1;
		CityStatistics cityStatistics = null;
		if (leaderboard.IsDailyChallenge)
		{
			DailyChallengeResult dailyChallengeResult = Profile.Instance.GetDailyChallengeResult(leaderboard.DailyChallengeId);
			if (dailyChallengeResult != null)
			{
				num = dailyChallengeResult.Score;
				num2 = dailyChallengeResult.DayCount;
				global::Metro.Debug.Log("Platform: Found local daily challenge result ({0}) for {1}.", new object[] { num, leaderboard.DailyChallengeId });
			}
			else
			{
				global::Metro.Debug.Log("Platform: Found no local daily challenge result for {0}.", new object[] { leaderboard.DailyChallengeId });
			}
		}
		else if (leaderboard.CityId != null)
		{
			cityStatistics = Profile.Instance.GetCityProfile(leaderboard.CityId).GetStatistics(leaderboard.Mode);
			num = cityStatistics.MaxTrips;
			num2 = cityStatistics.MaxTripsDayCount;
		}
		LeaderboardEntry localEntry = leaderboard.GetLocalEntry();
		int num3 = ((localEntry != null) ? localEntry.Score : (-1));
		global::Metro.Debug.Log("Platform: SyncPlayerScore({0}). The player's local score is {1}, remote score is {2}.", new object[] { text, num, num3 });
		if (num3 > 0 && num3 > num)
		{
			if (leaderboard.IsDailyChallenge)
			{
				global::Metro.Debug.Log("Platform: SyncPlayerScore({0}). Updating daily challenge score to {1}.", new object[] { text, num3 });
				Profile.Instance.AddDailyChallengeResult(leaderboard.DailyChallengeId, num3, 0);
			}
			else if (cityStatistics != null)
			{
				global::Metro.Debug.Log("Platform: SyncPlayerScore({0}). Updating city's maximum trips to {1}.", new object[] { text, num3 });
				cityStatistics.MaxTrips = num3;
			}
			Main.Instance.HandleProfileChanged();
			return Platform.PlayerScoreSyncResult.RemoteSyncedToLocal;
		}
		if (num <= 0 || num <= num3)
		{
			return Platform.PlayerScoreSyncResult.AlreadySynced;
		}
		if (trustLocalScore && num2 > 0)
		{
			global::Metro.Debug.Log("Platform: SyncPlayerScore({0}). Uploading trusted local score of {1}, in {2} days.", new object[] { text, num, num2 });
			leaderboard.UploadScore(num, num2, Leaderboard.ScoreType.Interim, false);
			return Platform.PlayerScoreSyncResult.LocalSyncedToRemote;
		}
		global::Metro.Debug.Log("Platform: SyncPlayerScore({0}). Ignoring local score of {1}. Using the remote's score of {2} instead.", new object[] { text, num, num3 });
		return Platform.PlayerScoreSyncResult.IgnoringHigherLocal;
	}

	// Token: 0x06001F64 RID: 8036 RVA: 0x000CE8AA File Offset: 0x000CCAAA
	protected void UpdateRateURL()
	{
		bool isRetailDemo = Main.IsRetailDemo;
	}

	// Token: 0x06001F65 RID: 8037 RVA: 0x000CE8B2 File Offset: 0x000CCAB2
	private IEnumerator FetchRateURL(string url)
	{
		UnityWebRequest www = UnityWebRequest.Get(url);
		yield return www.SendWebRequest();
		if (www.error == null && www.downloadHandler.text != null)
		{
			JSON.Dictionary dictionary = JSON.LoadFromString(www.downloadHandler.text) as JSON.Dictionary;
			if (dictionary != null)
			{
				JSON.Dictionary dictionary2 = dictionary.GetDictionary("links");
				if (dictionary2 != null)
				{
					string @string = dictionary2.GetString(this.Id);
					if (@string != null)
					{
						global::Metro.Debug.Log("Platform: Updating rate URL to {0}.", new object[] { @string });
						this.RateURL = @string;
					}
				}
			}
		}
		else
		{
			global::Metro.Debug.Log(www.error);
		}
		yield break;
	}

	// Token: 0x06001F66 RID: 8038 RVA: 0x000CE8C8 File Offset: 0x000CCAC8
	private IEnumerator GetLatestVersion(string token, string updateUrl)
	{
		if (Main.IsRetailDemo)
		{
			yield return false;
		}
		string text = string.Format("https://api.dinopoloclub.com/1/minimetro/version/{0}/", token);
		UnityWebRequest www = UnityWebRequest.Get(text);
		yield return www.SendWebRequest();
		if (www.error == null)
		{
			JSON.Dictionary versionDictionary = JSON.LoadFromString(www.downloadHandler.text) as JSON.Dictionary;
			if (versionDictionary == null)
			{
				global::Metro.Debug.LogWarning("Platform: Unable to parse version text.", Array.Empty<object>());
				yield return false;
			}
			string remoteName = versionDictionary.GetString("name");
			if (remoteName == null)
			{
				global::Metro.Debug.LogWarning("Platform: Unable to parse remote name.", Array.Empty<object>());
				yield return false;
			}
			ulong num = 0UL;
			try
			{
				num = ulong.Parse(versionDictionary.GetString("timestamp"));
			}
			catch
			{
				global::Metro.Debug.LogWarning("Platform: Unable to parse remote timestamp.", Array.Empty<object>());
			}
			global::Metro.Debug.Log("Platform: Remote version is {0} ({1}), local version is {2} ({3}).", new object[]
			{
				num,
				remoteName,
				global::Version.Timestamp,
				global::Version.Name
			});
			if (num > global::Version.Timestamp)
			{
				LocalizedString localizedString;
				if (updateUrl != null)
				{
					localizedString = LocaleDatabase.Instance.CurrentLocale.GetString(new StringKey(StringId.UPDATE_MESSAGE, new Dictionary<StringParameterId, string>
					{
						{
							StringParameterId.UPDATE_VERSION,
							remoteName
						},
						{
							StringParameterId.UPDATE_URL,
							updateUrl
						}
					}));
				}
				else
				{
					localizedString = LocaleDatabase.Instance.CurrentLocale.GetString(new StringKey(StringId.UPDATE_NO_LINK_MESSAGE, new Dictionary<StringParameterId, string> { 
					{
						StringParameterId.UPDATE_VERSION,
						remoteName
					} }));
				}
				NotificationSystem.Instance.AddNotification(localizedString, NotificationSystem.Position.BOTTOM_LEFT, null);
			}
			versionDictionary = null;
			remoteName = null;
		}
		else
		{
			global::Metro.Debug.Log(www.error);
		}
		yield break;
	}

	// Token: 0x06001F67 RID: 8039 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool SupportsUgc()
	{
		return false;
	}

	// Token: 0x06001F68 RID: 8040 RVA: 0x000CE8E0 File Offset: 0x000CCAE0
	public virtual List<string> GetUgcPaths()
	{
		List<string> list = new List<string>();
		if (this.SupportsUgc())
		{
			string text = string.Format("{0}/{1}", Application.persistentDataPath, "mod");
			if (!global::System.IO.Directory.Exists(text))
			{
				global::System.IO.Directory.CreateDirectory(text);
			}
			list.AddRange(global::System.IO.Directory.GetDirectories(text));
			return list;
		}
		return list;
	}

	// Token: 0x170007CD RID: 1997
	// (get) Token: 0x06001F69 RID: 8041 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool CanUploadUgc
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06001F6A RID: 8042 RVA: 0x0000F230 File Offset: 0x0000D430
	public virtual bool SubscribedToUgc(string publishedFieldId)
	{
		return true;
	}

	// Token: 0x06001F6B RID: 8043 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void VisitUgc(CityDefinition ugcCity)
	{
	}

	// Token: 0x06001F6C RID: 8044 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool UploadUgc(CityDefinition ugcCity)
	{
		return false;
	}

	// Token: 0x06001F6D RID: 8045 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void StartPlaytimeTracking(CityDefinition city)
	{
	}

	// Token: 0x06001F6E RID: 8046 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void StopPlaytimeTracking()
	{
	}

	// Token: 0x06001F6F RID: 8047 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void StopPlaytimeTracking(CityDefinition city)
	{
	}

	// Token: 0x170007CE RID: 1998
	// (get) Token: 0x06001F70 RID: 8048 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool SupportsAntiAddictionProfiles
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170007CF RID: 1999
	// (get) Token: 0x06001F71 RID: 8049 RVA: 0x0000F230 File Offset: 0x0000D430
	public virtual bool SupportsSocialMediaLinks
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170007D0 RID: 2000
	// (get) Token: 0x06001F72 RID: 8050 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool SuppressOfflineErrors
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170007D1 RID: 2001
	// (get) Token: 0x06001F73 RID: 8051 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool HasMiniversaryLink
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170007D2 RID: 2002
	// (get) Token: 0x06001F74 RID: 8052 RVA: 0x0006F258 File Offset: 0x0006D458
	public virtual StringId MiniversaryCrossPromoStringId
	{
		get
		{
			return StringId.NONE;
		}
	}

	// Token: 0x06001F75 RID: 8053 RVA: 0x000CE92E File Offset: 0x000CCB2E
	public virtual void FollowMiniversaryLink()
	{
		Application.OpenURL("https://dinopoloclub.com/games/mini-motorways/");
	}

	// Token: 0x04001521 RID: 5409
	private static Platform instance;

	// Token: 0x04001522 RID: 5410
	private string statusMessage;

	// Token: 0x04001523 RID: 5411
	private PlatformLeaderboardState leaderboardState;

	// Token: 0x020002E1 RID: 737
	protected enum PlayerScoreSyncResult
	{
		// Token: 0x04001531 RID: 5425
		AlreadySynced,
		// Token: 0x04001532 RID: 5426
		RemoteSyncedToLocal,
		// Token: 0x04001533 RID: 5427
		LocalSyncedToRemote,
		// Token: 0x04001534 RID: 5428
		IgnoringHigherLocal
	}

	// Token: 0x020002E2 RID: 738
	// (Invoke) Token: 0x06001F77 RID: 8055
	public delegate void PlatformEventDelegate(Platform platform);

	// Token: 0x020002E3 RID: 739
	// (Invoke) Token: 0x06001F7B RID: 8059
	public delegate void PlatformStatusChangeDelegate(Platform platform, string status);

	// Token: 0x020002E4 RID: 740
	// (Invoke) Token: 0x06001F7F RID: 8063
	public delegate void InternetConnectivityChangeDelegate(Platform platform, bool hasInternetConnection);

	// Token: 0x020002E5 RID: 741
	public enum StoreRatingType
	{
		// Token: 0x04001536 RID: 5430
		OptInRating,
		// Token: 0x04001537 RID: 5431
		AutomaticRating
	}

	// Token: 0x020002E6 RID: 742
	public enum HapticEventType
	{
		// Token: 0x04001539 RID: 5433
		LinkStation,
		// Token: 0x0400153A RID: 5434
		UnlinkStation,
		// Token: 0x0400153B RID: 5435
		AssetHover,
		// Token: 0x0400153C RID: 5436
		CloseLine,
		// Token: 0x0400153D RID: 5437
		Default
	}
}
