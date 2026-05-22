using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Metro;
using UnityEngine;

// Token: 0x0200030C RID: 780
public class Profile
{
	// Token: 0x1700081A RID: 2074
	// (get) Token: 0x0600209B RID: 8347 RVA: 0x000D4A3E File Offset: 0x000D2C3E
	// (set) Token: 0x0600209C RID: 8348 RVA: 0x000D4A46 File Offset: 0x000D2C46
	public AaProfileData ActiveAaProfile { get; private set; }

	// Token: 0x1700081B RID: 2075
	// (get) Token: 0x0600209D RID: 8349 RVA: 0x000D4A4F File Offset: 0x000D2C4F
	// (set) Token: 0x0600209E RID: 8350 RVA: 0x000D4A57 File Offset: 0x000D2C57
	public bool IsIgnoringPlatform { get; set; }

	// Token: 0x1700081C RID: 2076
	// (get) Token: 0x0600209F RID: 8351 RVA: 0x000D4A60 File Offset: 0x000D2C60
	// (set) Token: 0x060020A0 RID: 8352 RVA: 0x000D4A68 File Offset: 0x000D2C68
	public bool IsIsolating { get; set; }

	// Token: 0x1700081D RID: 2077
	// (get) Token: 0x060020A1 RID: 8353 RVA: 0x000D4A71 File Offset: 0x000D2C71
	// (set) Token: 0x060020A2 RID: 8354 RVA: 0x000D4A87 File Offset: 0x000D2C87
	public GameMode GameMode
	{
		get
		{
			if (Main.IsExpo)
			{
				return GameMode.CLASSIC;
			}
			return this.profileData.GameMode;
		}
		set
		{
			if (this.profileData.GameMode == value)
			{
				return;
			}
			this.profileData.GameMode = value;
			this.OnGameModeChanged();
		}
	}

	// Token: 0x060020A3 RID: 8355 RVA: 0x000D4AAC File Offset: 0x000D2CAC
	private void OnGameModeChanged()
	{
		int i = 0;
		while (i < this.gameModeListeners.Count)
		{
			if (!this.gameModeListeners[i].IsAlive)
			{
				this.gameModeListeners.RemoveAt(i);
			}
			else
			{
				IGameModeListener gameModeListener = this.gameModeListeners[i].Target as IGameModeListener;
				if (gameModeListener != null)
				{
					gameModeListener.HandleGameModeChanged(this.GameMode);
				}
				i++;
			}
		}
	}

	// Token: 0x060020A4 RID: 8356 RVA: 0x000D4B16 File Offset: 0x000D2D16
	public void AddGameModeListener(IGameModeListener gameModeListener)
	{
		this.gameModeListeners.Add(new WeakReference(gameModeListener));
	}

	// Token: 0x1700081E RID: 2078
	// (get) Token: 0x060020A5 RID: 8357 RVA: 0x000D4B29 File Offset: 0x000D2D29
	public bool HasAnySavedGames
	{
		get
		{
			return this.localSavedGame != null || this.foreignSavedGames.Count > 0;
		}
	}

	// Token: 0x1700081F RID: 2079
	// (get) Token: 0x060020A6 RID: 8358 RVA: 0x000D4B43 File Offset: 0x000D2D43
	// (set) Token: 0x060020A7 RID: 8359 RVA: 0x000D4B4C File Offset: 0x000D2D4C
	public GameArchive LocalSavedGame
	{
		get
		{
			return this.localSavedGame;
		}
		set
		{
			if (value == this.localSavedGame)
			{
				return;
			}
			if (value == null)
			{
				Platform.Instance.DeleteGameArchiveFromCloud(Device.Id);
				this.DeleteLocalArchivedGameFromFileSystem();
				this.localSavedGame = null;
			}
			else
			{
				this.localSavedGame = value;
				this.SaveGameArchive(this.localSavedGame);
			}
			Main.Instance.HandleSavedGamesChanged();
		}
	}

	// Token: 0x17000820 RID: 2080
	// (get) Token: 0x060020A8 RID: 8360 RVA: 0x000D4BA3 File Offset: 0x000D2DA3
	public IReadOnlyList<GameArchive> ForeignSavedGames
	{
		get
		{
			return this.foreignSavedGames;
		}
	}

	// Token: 0x060020A9 RID: 8361 RVA: 0x000D4BAC File Offset: 0x000D2DAC
	public void AddSavedGame(GameArchive gameArchive)
	{
		bool flag;
		if (gameArchive.DeviceId == Device.Id)
		{
			this.localSavedGame = gameArchive;
			global::Metro.Debug.Log("Adding new game archive as a local archive.");
			flag = true;
		}
		else
		{
			if (!Platform.Instance.CanResumeForeignArchives)
			{
				return;
			}
			bool flag2 = false;
			for (int i = 0; i < this.foreignSavedGames.Count; i++)
			{
				if (this.foreignSavedGames[i].DeviceId == gameArchive.DeviceId)
				{
					flag2 = true;
					this.foreignSavedGames[i] = gameArchive;
					break;
				}
			}
			if (!flag2)
			{
				this.foreignSavedGames.Add(gameArchive);
			}
			global::Metro.Debug.Log("Adding new game archive as a foreign archive from device {0}.", new object[] { gameArchive.DeviceId });
			flag = true;
		}
		if (flag)
		{
			Main.Instance.HandleSavedGamesChanged();
		}
	}

	// Token: 0x060020AA RID: 8362 RVA: 0x000D4C70 File Offset: 0x000D2E70
	public void RemoveSavedGame(string deviceId)
	{
		bool flag = false;
		if (this.localSavedGame != null && this.localSavedGame.DeviceId == deviceId)
		{
			this.localSavedGame = null;
			this.DeleteLocalArchivedGameFromFileSystem();
			flag = true;
		}
		int i = 0;
		while (i < this.foreignSavedGames.Count)
		{
			if (this.foreignSavedGames[i].DeviceId == deviceId)
			{
				this.foreignSavedGames.RemoveAt(i);
				flag = true;
			}
			else
			{
				i++;
			}
		}
		if (flag)
		{
			Main.Instance.HandleSavedGamesChanged();
		}
	}

	// Token: 0x17000821 RID: 2081
	// (get) Token: 0x060020AB RID: 8363 RVA: 0x000D47EB File Offset: 0x000D29EB
	public string PlayerId
	{
		get
		{
			return "default";
		}
	}

	// Token: 0x060020AC RID: 8364 RVA: 0x000D4CF5 File Offset: 0x000D2EF5
	public void SetCloudGameArchive(GameArchive archive)
	{
		this.localSavedGame = archive;
	}

	// Token: 0x060020AD RID: 8365 RVA: 0x000D4CFE File Offset: 0x000D2EFE
	public void DeleteArchivedGame(GameArchive archive)
	{
		Platform.Instance.DeleteGameArchiveFromCloud(archive.DeviceId);
		this.RemoveSavedGame(archive.DeviceId);
	}

	// Token: 0x060020AE RID: 8366 RVA: 0x000D4D20 File Offset: 0x000D2F20
	private void DeleteLocalArchivedGameFromFileSystem()
	{
		try
		{
			File.Delete(this.ArchivePath);
		}
		catch (Exception ex)
		{
			global::Metro.Debug.Log("Profile: Failed to delete game archive.");
			global::Metro.Debug.Log(ex.ToString());
		}
		string legacyPath = Profile.GetLegacyPath(this.ArchivePath);
		if (legacyPath != null)
		{
			try
			{
				File.Delete(legacyPath);
			}
			catch (Exception)
			{
			}
		}
	}

	// Token: 0x17000822 RID: 2082
	// (get) Token: 0x060020AF RID: 8367 RVA: 0x000D4D88 File Offset: 0x000D2F88
	// (set) Token: 0x060020B0 RID: 8368 RVA: 0x000D4D90 File Offset: 0x000D2F90
	public int ScreenWidth
	{
		get
		{
			return this.screenWidth;
		}
		set
		{
			this.screenWidth = value;
		}
	}

	// Token: 0x17000823 RID: 2083
	// (get) Token: 0x060020B1 RID: 8369 RVA: 0x000D4D99 File Offset: 0x000D2F99
	// (set) Token: 0x060020B2 RID: 8370 RVA: 0x000D4DA1 File Offset: 0x000D2FA1
	public int ScreenHeight
	{
		get
		{
			return this.screenHeight;
		}
		set
		{
			this.screenHeight = value;
		}
	}

	// Token: 0x17000824 RID: 2084
	// (get) Token: 0x060020B3 RID: 8371 RVA: 0x000D4DAA File Offset: 0x000D2FAA
	// (set) Token: 0x060020B4 RID: 8372 RVA: 0x000D4DB5 File Offset: 0x000D2FB5
	public bool IsScreenWindowed
	{
		get
		{
			return this.isScreenWindowed != 0;
		}
		set
		{
			this.isScreenWindowed = (value ? 1 : 0);
		}
	}

	// Token: 0x17000825 RID: 2085
	// (get) Token: 0x060020B5 RID: 8373 RVA: 0x000D4DC4 File Offset: 0x000D2FC4
	// (set) Token: 0x060020B6 RID: 8374 RVA: 0x000D4DCC File Offset: 0x000D2FCC
	public int DisplayIndex
	{
		get
		{
			return this.displayIndex;
		}
		set
		{
			this.displayIndex = value;
		}
	}

	// Token: 0x17000826 RID: 2086
	// (get) Token: 0x060020B7 RID: 8375 RVA: 0x000D4DD5 File Offset: 0x000D2FD5
	// (set) Token: 0x060020B8 RID: 8376 RVA: 0x000D4DE2 File Offset: 0x000D2FE2
	public bool IsNightModeOn
	{
		get
		{
			return this.profileData.IsNightModeOn;
		}
		set
		{
			if (this.profileData.IsNightModeOn != value)
			{
				this.profileData.IsNightModeOn = value;
				Main.Instance.HandleThemeChanged();
			}
		}
	}

	// Token: 0x17000827 RID: 2087
	// (get) Token: 0x060020B9 RID: 8377 RVA: 0x000D4E08 File Offset: 0x000D3008
	// (set) Token: 0x060020BA RID: 8378 RVA: 0x000D4E15 File Offset: 0x000D3015
	public bool IsColorblindModeOn
	{
		get
		{
			return this.profileData.IsColorblindModeOn;
		}
		set
		{
			if (this.profileData.IsColorblindModeOn != value)
			{
				this.profileData.IsColorblindModeOn = value;
				Main.Instance.HandleThemeChanged();
			}
		}
	}

	// Token: 0x17000828 RID: 2088
	// (get) Token: 0x060020BB RID: 8379 RVA: 0x000D4E3B File Offset: 0x000D303B
	// (set) Token: 0x060020BC RID: 8380 RVA: 0x000D4E5B File Offset: 0x000D305B
	public bool IsSkippingTransitions
	{
		get
		{
			return this.profileData.IsSkippingTransitions || Main.Instance.DeepLink.hasChallengeToUse;
		}
		set
		{
			if (this.profileData.IsSkippingTransitions != value)
			{
				this.profileData.IsSkippingTransitions = value;
			}
		}
	}

	// Token: 0x17000829 RID: 2089
	// (get) Token: 0x060020BD RID: 8381 RVA: 0x000D4E77 File Offset: 0x000D3077
	// (set) Token: 0x060020BE RID: 8382 RVA: 0x000D4E84 File Offset: 0x000D3084
	public bool IsAudioOn
	{
		get
		{
			return this.profileData.IsAudioOn;
		}
		set
		{
			if (this.profileData.IsAudioOn != value)
			{
				this.profileData.IsAudioOn = value;
			}
		}
	}

	// Token: 0x1700082A RID: 2090
	// (get) Token: 0x060020BF RID: 8383 RVA: 0x000D4EA0 File Offset: 0x000D30A0
	// (set) Token: 0x060020C0 RID: 8384 RVA: 0x000D4EAD File Offset: 0x000D30AD
	public bool IsAudioMinimal
	{
		get
		{
			return this.profileData.IsAudioMinimal;
		}
		set
		{
			this.profileData.IsAudioMinimal = value;
		}
	}

	// Token: 0x1700082B RID: 2091
	// (get) Token: 0x060020C1 RID: 8385 RVA: 0x000D4EBB File Offset: 0x000D30BB
	// (set) Token: 0x060020C2 RID: 8386 RVA: 0x000D4EC8 File Offset: 0x000D30C8
	public int Volume
	{
		get
		{
			return this.profileData.Volume;
		}
		set
		{
			this.profileData.Volume = value;
			AudioSystem.Instance.UpdateVolume();
		}
	}

	// Token: 0x1700082C RID: 2092
	// (get) Token: 0x060020C3 RID: 8387 RVA: 0x000D4EE0 File Offset: 0x000D30E0
	// (set) Token: 0x060020C4 RID: 8388 RVA: 0x000D4EED File Offset: 0x000D30ED
	public bool IsAssetPanelLocked
	{
		get
		{
			return this.profileData.IsAssetPanelLocked;
		}
		set
		{
			this.profileData.IsAssetPanelLocked = value;
		}
	}

	// Token: 0x1700082D RID: 2093
	// (get) Token: 0x060020C5 RID: 8389 RVA: 0x000D4EFB File Offset: 0x000D30FB
	// (set) Token: 0x060020C6 RID: 8390 RVA: 0x000D4F16 File Offset: 0x000D3116
	public bool ShowFriends
	{
		get
		{
			return Platform.Instance.HasSocialLeaderboard && this.profileData.ShowFriends;
		}
		set
		{
			this.profileData.ShowFriends = value;
		}
	}

	// Token: 0x1700082E RID: 2094
	// (get) Token: 0x060020C7 RID: 8391 RVA: 0x000D4F24 File Offset: 0x000D3124
	// (set) Token: 0x060020C8 RID: 8392 RVA: 0x000D4F3A File Offset: 0x000D313A
	public bool HasPlayedTutorial
	{
		get
		{
			return !Main.IsExpo && this.profileData.HasPlayedTutorial;
		}
		set
		{
			this.profileData.HasPlayedTutorial = value;
		}
	}

	// Token: 0x1700082F RID: 2095
	// (get) Token: 0x060020C9 RID: 8393 RVA: 0x000D4F48 File Offset: 0x000D3148
	// (set) Token: 0x060020CA RID: 8394 RVA: 0x000D4F55 File Offset: 0x000D3155
	public ulong LastVersionRated
	{
		get
		{
			return this.profileData.LastVersionRated;
		}
		set
		{
			this.profileData.LastVersionRated = value;
		}
	}

	// Token: 0x17000830 RID: 2096
	// (get) Token: 0x060020CB RID: 8395 RVA: 0x000D4F63 File Offset: 0x000D3163
	// (set) Token: 0x060020CC RID: 8396 RVA: 0x000D4F70 File Offset: 0x000D3170
	public int NumGamesSinceRatingRequest
	{
		get
		{
			return this.profileData.NumGamesSinceRatingRequest;
		}
		set
		{
			this.profileData.NumGamesSinceRatingRequest = value;
		}
	}

	// Token: 0x17000831 RID: 2097
	// (get) Token: 0x060020CD RID: 8397 RVA: 0x000D4F7E File Offset: 0x000D317E
	// (set) Token: 0x060020CE RID: 8398 RVA: 0x000D4F8B File Offset: 0x000D318B
	public int NumGamesThatPassRatingCheck
	{
		get
		{
			return this.profileData.NumGamesThatPassRatingCheck;
		}
		set
		{
			this.profileData.NumGamesThatPassRatingCheck = value;
		}
	}

	// Token: 0x060020CF RID: 8399 RVA: 0x000D4F99 File Offset: 0x000D3199
	public bool HasMessageBeenViewed(int messageId)
	{
		return this.profileData.HasMessageBeenViewed(messageId);
	}

	// Token: 0x060020D0 RID: 8400 RVA: 0x000D4FA7 File Offset: 0x000D31A7
	public void MessageViewed(int messageId)
	{
		this.profileData.MessageViewed(messageId);
	}

	// Token: 0x17000832 RID: 2098
	// (get) Token: 0x060020D1 RID: 8401 RVA: 0x000D4FB5 File Offset: 0x000D31B5
	// (set) Token: 0x060020D2 RID: 8402 RVA: 0x000D4FC2 File Offset: 0x000D31C2
	public string LocaleId
	{
		get
		{
			return this.profileData.LocaleId;
		}
		set
		{
			this.profileData.LocaleId = value;
			LocaleDatabase.Instance.CurrentLocaleId = value;
		}
	}

	// Token: 0x17000833 RID: 2099
	// (get) Token: 0x060020D3 RID: 8403 RVA: 0x0000F230 File Offset: 0x0000D430
	public bool SyncToCloud
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000834 RID: 2100
	// (get) Token: 0x060020D4 RID: 8404 RVA: 0x000D4FDB File Offset: 0x000D31DB
	// (set) Token: 0x060020D5 RID: 8405 RVA: 0x000D4FE8 File Offset: 0x000D31E8
	public bool UseHaptic
	{
		get
		{
			return this.profileData.AreHapticsEnabled;
		}
		set
		{
			this.profileData.AreHapticsEnabled = value;
		}
	}

	// Token: 0x060020D6 RID: 8406 RVA: 0x000D4FF8 File Offset: 0x000D31F8
	public bool LoadLocal()
	{
		if (this.hasLoadedLocal)
		{
			return true;
		}
		this.hasLoadedLocal = true;
		if (this.IsIsolating)
		{
			return true;
		}
		JSON.Dictionary dictionary = this.LoadJSONDictionary(this.LocalPath);
		if (dictionary == null)
		{
			string legacyPath = Profile.GetLegacyPath(this.LocalPath);
			if (legacyPath != null)
			{
				dictionary = this.LoadJSONDictionary(legacyPath);
			}
			if (dictionary == null)
			{
				return false;
			}
		}
		if (dictionary.ContainsKey("screenResolution"))
		{
			JSON.Array array = dictionary.GetArray("screenResolution");
			if (array != null && array.Count == 2)
			{
				this.screenWidth = array.GetInt(0);
				this.screenHeight = array.GetInt(1);
			}
		}
		if (dictionary.ContainsKey("screenWindowed"))
		{
			this.isScreenWindowed = dictionary.GetInt("screenWindowed", 0);
		}
		if (dictionary.ContainsKey("fxSupport"))
		{
			this.fxSupport = (FxSupport)Enum.Parse(typeof(FxSupport), dictionary.GetString("fxSupport"));
			if (this.fxSupport == FxSupport.Testing)
			{
				global::Metro.Debug.Log("Profile: Encountered FxSupport.Testing; assuming system is incompatible.");
				this.fxSupport = FxSupport.Unsupported;
			}
		}
		if (dictionary.ContainsKey("displayIndex"))
		{
			this.displayIndex = dictionary.GetInt("displayIndex", 0);
		}
		if (dictionary.ContainsKey("haptic"))
		{
			this._areLegacyHapticsDisabled = !dictionary.GetBool("haptic");
			if (this._areLegacyHapticsDisabled)
			{
				this.profileData.AreHapticsEnabled = false;
			}
		}
		JSON.Array array2 = dictionary.GetArray("aaProfiles");
		if (array2 != null)
		{
			for (int i = 0; i < array2.Count; i++)
			{
				AaProfileData aaProfileData = AaProfileData.FromJSON(array2.GetDictionary(i));
				if (aaProfileData != null)
				{
					this.aaProfiles.Add(aaProfileData);
				}
			}
		}
		return true;
	}

	// Token: 0x060020D7 RID: 8407 RVA: 0x000D5190 File Offset: 0x000D3390
	public bool LoadRoaming()
	{
		if (this.IsIsolating)
		{
			return true;
		}
		bool flag = false;
		if (Main.IsExhibition || Main.IsRetailDemo)
		{
			this.ResetTips();
			return flag;
		}
		this.localSavedGame = this.LoadGameArchive();
		List<string> list = new List<string>();
		string legacyPath = Profile.GetLegacyPath(this.RoamingPath);
		if (legacyPath != null)
		{
			list.Add(legacyPath);
		}
		list.Add(this.RoamingPath);
		for (int i = 0; i < list.Count; i++)
		{
			JSON.Dictionary dictionary = this.LoadJSONDictionary(list[i]);
			if (dictionary != null)
			{
				ProfileData profileData = ProfileData.FromJSON(dictionary);
				if (profileData != null)
				{
					if (this._areLegacyHapticsDisabled)
					{
						this.profileData.AreHapticsEnabled = false;
					}
					this.profileData.Merge(profileData);
					flag = true;
				}
			}
		}
		LocaleDatabase.Instance.CurrentLocaleId = this.LocaleId;
		AudioSystem.Instance.UpdateVolume();
		return flag;
	}

	// Token: 0x060020D8 RID: 8408 RVA: 0x000D5264 File Offset: 0x000D3464
	public bool MergeCloudProfile(ProfileData cloudProfileData)
	{
		if (this.IsIsolating)
		{
			return true;
		}
		bool isNightModeOn = this.IsNightModeOn;
		bool isColorblindModeOn = this.IsColorblindModeOn;
		GameMode gameMode = this.GameMode;
		this.profileData.Merge(cloudProfileData);
		if (this.GameMode != gameMode)
		{
			this.OnGameModeChanged();
		}
		if (isNightModeOn != this.IsNightModeOn || isColorblindModeOn != this.IsColorblindModeOn)
		{
			Main.Instance.HandleThemeChanged();
		}
		if (!Main.Instance.IsInGame)
		{
			LocaleDatabase.Instance.CurrentLocaleId = this.LocaleId;
		}
		Main.Instance.HandleProfileChanged();
		if (cloudProfileData.Merge(this.profileData) == MergeResult.Changes)
		{
			this.SaveToCloud(null);
		}
		return true;
	}

	// Token: 0x060020D9 RID: 8409 RVA: 0x000D5304 File Offset: 0x000D3504
	public bool Save()
	{
		if (this.IsIsolating)
		{
			return true;
		}
		if (Main.IsRetailDemo)
		{
			return false;
		}
		Dictionary<string, object> dictionary = this.profileData.ToDictionary();
		if (dictionary == null)
		{
			return false;
		}
		string text = Json.Serialize(dictionary);
		if (text == null)
		{
			return false;
		}
		string roamingPath = this.RoamingPath;
		if (this.SyncToCloud)
		{
			this.SaveToCloud(text);
		}
		StreamWriter streamWriter = null;
		try
		{
			streamWriter = new StreamWriter(roamingPath);
		}
		catch (Exception ex)
		{
			global::Metro.Debug.LogWarning("Profile: Unable to open stream '{0}'.", new object[] { roamingPath });
			global::Metro.Debug.LogWarning("{0}", new object[] { ex });
		}
		if (streamWriter == null)
		{
			return false;
		}
		try
		{
			streamWriter.Write(text);
			streamWriter.Close();
		}
		catch (Exception ex2)
		{
			global::Metro.Debug.LogWarning("Profile: Unable to save stream '{0}'.", new object[] { roamingPath });
			global::Metro.Debug.LogWarning("{0}", new object[] { ex2 });
		}
		return true;
	}

	// Token: 0x060020DA RID: 8410 RVA: 0x000D53F0 File Offset: 0x000D35F0
	private bool SaveToCloud(string jsonProfile = null)
	{
		if (this.IsIsolating)
		{
			return true;
		}
		if (jsonProfile == null)
		{
			Dictionary<string, object> dictionary = this.profileData.ToDictionary();
			if (dictionary == null)
			{
				return false;
			}
			jsonProfile = Json.Serialize(dictionary);
		}
		if (jsonProfile == null)
		{
			return false;
		}
		byte[] bytes = Encoding.Unicode.GetBytes(jsonProfile);
		Platform.Instance.WriteProfileToCloud(bytes);
		return true;
	}

	// Token: 0x060020DB RID: 8411 RVA: 0x000D5444 File Offset: 0x000D3644
	public bool SaveLocal()
	{
		if (this.IsIsolating)
		{
			return true;
		}
		string localPath = this.LocalPath;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["screenResolution"] = new int[] { this.screenWidth, this.screenHeight };
		dictionary["screenWindowed"] = this.isScreenWindowed;
		dictionary["displayIndex"] = this.displayIndex;
		dictionary["fxSupport"] = this.fxSupport.ToString();
		List<object> list = new List<object>();
		foreach (AaProfileData aaProfileData in this.aaProfiles)
		{
			list.Add(aaProfileData.ToJSON());
		}
		dictionary["aaProfiles"] = list;
		string text = Json.Serialize(dictionary);
		if (text == null)
		{
			return false;
		}
		try
		{
			StreamWriter streamWriter = new StreamWriter(localPath);
			if (streamWriter == null)
			{
				return false;
			}
			streamWriter.Write(text);
			streamWriter.Close();
		}
		catch (Exception ex)
		{
			global::Metro.Debug.LogWarning("Profile: Unable to save stream '{0}'.", new object[] { localPath });
			global::Metro.Debug.LogWarning("{0}", new object[] { ex });
		}
		return true;
	}

	// Token: 0x17000835 RID: 2101
	// (get) Token: 0x060020DC RID: 8412 RVA: 0x000D55A0 File Offset: 0x000D37A0
	// (set) Token: 0x060020DD RID: 8413 RVA: 0x000D55A8 File Offset: 0x000D37A8
	public FxSupport FxSupport
	{
		get
		{
			return this.fxSupport;
		}
		set
		{
			this.fxSupport = value;
			global::Metro.Debug.Log("Profile: Setting FxSupport to {0} on frame {1}.", new object[]
			{
				value,
				Time.frameCount
			});
			this.SaveLocal();
		}
	}

	// Token: 0x060020DE RID: 8414 RVA: 0x000D55DE File Offset: 0x000D37DE
	public bool IsTipRequired(Type tipType)
	{
		return !(tipType == FAQTip.Type) && !(tipType == AchievementModeIconTip.Type) && this.profileData.IsTipRequired(tipType);
	}

	// Token: 0x060020DF RID: 8415 RVA: 0x000D5608 File Offset: 0x000D3808
	public void SetTipRequired(Type tipType, bool isRequired)
	{
		if (this.profileData.SetTipRequired(tipType, isRequired))
		{
			this.Save();
		}
	}

	// Token: 0x060020E0 RID: 8416 RVA: 0x000D5620 File Offset: 0x000D3820
	public void ResetTips()
	{
		this.profileData.ResetTips();
	}

	// Token: 0x060020E1 RID: 8417 RVA: 0x000D562D File Offset: 0x000D382D
	public bool HasAssetBeenChosen(AssetType asset)
	{
		return this.profileData.HasAssetBeenChosen(asset);
	}

	// Token: 0x060020E2 RID: 8418 RVA: 0x000D563B File Offset: 0x000D383B
	public void SetAssetChosen(AssetType asset)
	{
		this.profileData.SetAssetChosen(asset);
	}

	// Token: 0x060020E3 RID: 8419 RVA: 0x000D5649 File Offset: 0x000D3849
	public void ResetChosenAssets()
	{
		this.profileData.ResetChosenAssets();
	}

	// Token: 0x060020E4 RID: 8420 RVA: 0x000D5656 File Offset: 0x000D3856
	public CityProfile GetCityProfile(string cityId)
	{
		return this.profileData.GetCityProfile(cityId);
	}

	// Token: 0x060020E5 RID: 8421 RVA: 0x000D5664 File Offset: 0x000D3864
	public void AddDailyChallengeResult(string leaderboardId, int score, int dayCount)
	{
		this.profileData.AddDailyChallengeResult(leaderboardId, score, dayCount);
	}

	// Token: 0x060020E6 RID: 8422 RVA: 0x000D5674 File Offset: 0x000D3874
	public DailyChallengeResult GetDailyChallengeResult(string leaderboardId)
	{
		return this.profileData.GetDailyChallengeResult(leaderboardId);
	}

	// Token: 0x060020E7 RID: 8423 RVA: 0x000D5682 File Offset: 0x000D3882
	public void CompleteAchievement(string achievementId, bool markAsNewlyUnlocked = true, bool ignoreHidden = false)
	{
		this.profileData.CompleteAchievement(achievementId, markAsNewlyUnlocked, ignoreHidden);
	}

	// Token: 0x060020E8 RID: 8424 RVA: 0x000D5692 File Offset: 0x000D3892
	public bool IsAchievementCompleted(string achievementId, bool ignoreHidden = false)
	{
		return this.profileData.IsAchievementCompleted(achievementId, ignoreHidden);
	}

	// Token: 0x060020E9 RID: 8425 RVA: 0x000D56A1 File Offset: 0x000D38A1
	public Achievement GetAchievement(string achievementId)
	{
		return this.profileData.GetAchievement(achievementId);
	}

	// Token: 0x060020EA RID: 8426 RVA: 0x000D56AF File Offset: 0x000D38AF
	public Achievement GetOrCreateAchievement(string achievementId)
	{
		return this.profileData.GetOrCreateAchievement(achievementId);
	}

	// Token: 0x060020EB RID: 8427 RVA: 0x000D56BD File Offset: 0x000D38BD
	public List<AaProfileData> AllAaProfiles()
	{
		return this.aaProfiles;
	}

	// Token: 0x060020EC RID: 8428 RVA: 0x000D56C8 File Offset: 0x000D38C8
	public AaProfileData GetAaProfile(string aaProfileId)
	{
		AaProfileData aaProfileData = null;
		for (int i = 0; i < this.aaProfiles.Count; i++)
		{
			if (this.aaProfiles[i].Id == aaProfileId)
			{
				aaProfileData = this.aaProfiles[i];
				break;
			}
		}
		return aaProfileData;
	}

	// Token: 0x060020ED RID: 8429 RVA: 0x000D5718 File Offset: 0x000D3918
	public AaProfileData GetOrCreateAaProfile(string aaProfileId)
	{
		AaProfileData aaProfileData = this.GetAaProfile(aaProfileId);
		if (aaProfileData == null)
		{
			aaProfileData = new AaProfileData(aaProfileId);
			this.aaProfiles.Add(aaProfileData);
		}
		return aaProfileData;
	}

	// Token: 0x060020EE RID: 8430 RVA: 0x000D5744 File Offset: 0x000D3944
	public void CreateNewAaProfile(AaProfileData newProfile)
	{
		this.aaProfiles.Add(newProfile);
		newProfile.IsSaved = true;
	}

	// Token: 0x060020EF RID: 8431 RVA: 0x000D5759 File Offset: 0x000D3959
	public void SelectAaProfile(AaProfileData aaProfile)
	{
		if (this.ActiveAaProfile != null)
		{
			Platform.Instance.AntiAddictionLogout();
		}
		this.ActiveAaProfile = aaProfile;
		if (aaProfile != null)
		{
			Platform.Instance.OnAntiAddictionProfileLogin(aaProfile.Id);
			aaProfile.UpdateLastPlayedTimestamp();
		}
		this.SaveLocal();
	}

	// Token: 0x060020F0 RID: 8432 RVA: 0x000D5794 File Offset: 0x000D3994
	public void DeleteAaProfile(AaProfileData aaProfile)
	{
		global::Metro.Debug.Assert(this.aaProfiles.Contains(aaProfile));
		if (this.ActiveAaProfile == aaProfile)
		{
			this.ActiveAaProfile = null;
		}
		this.aaProfiles.Remove(aaProfile);
		this.SaveLocal();
	}

	// Token: 0x060020F1 RID: 8433 RVA: 0x000D57CB File Offset: 0x000D39CB
	public void LogoutAaProfile()
	{
		if (this.ActiveAaProfile != null)
		{
			this.ActiveAaProfile.IsEditing = false;
		}
		this.SelectAaProfile(null);
	}

	// Token: 0x060020F2 RID: 8434 RVA: 0x000D57E8 File Offset: 0x000D39E8
	public void RecordGame(string cityId, GameMode mode, int numTrips, int peakAverageTrips, int duration, int playTime)
	{
		this.profileData.RecordGame(cityId, mode, numTrips, peakAverageTrips, duration, playTime);
		this.Save();
	}

	// Token: 0x060020F3 RID: 8435 RVA: 0x000D5808 File Offset: 0x000D3A08
	public static string GetUniqueImagePath(string filename)
	{
		Locale currentLocale = LocaleDatabase.Instance.CurrentLocale;
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
		string localString = currentLocale.GetString(new StringKey(StringId.IMAGES_DIRECTORY, new Dictionary<StringParameterId, string> { 
		{
			StringParameterId.MINI_METRO,
			currentLocale.GetString(StringId.MINI_METRO).localString
		} })).localString;
		string text = Path.Combine(folderPath, localString);
		string text2 = text;
		int num = 1;
		for (;;)
		{
			if (global::System.IO.Directory.Exists(text2))
			{
				if (Profile.HasWriteAccessToFolder(text2))
				{
					break;
				}
			}
			else
			{
				try
				{
					global::System.IO.Directory.CreateDirectory(text2);
					break;
				}
				catch
				{
				}
			}
			text2 = string.Format("{0} {1}", text, num);
			num++;
			if (num > 128)
			{
				goto Block_4;
			}
		}
		goto IL_0094;
		Block_4:
		return null;
		IL_0094:
		string text3 = "";
		int num2 = filename.LastIndexOf('.');
		if (num2 > 0)
		{
			text3 = filename.Substring(num2);
			filename = filename.Substring(0, num2);
		}
		num = 0;
		for (;;)
		{
			string text4 = string.Format("{0}{1}{2}", filename, (num == 0) ? "" : (" " + num.ToString()), text3);
			string text5 = Path.Combine(text2, text4);
			num++;
			if (num > 128)
			{
				break;
			}
			if (!File.Exists(text5))
			{
				return text5;
			}
		}
		return null;
	}

	// Token: 0x060020F4 RID: 8436 RVA: 0x000D5938 File Offset: 0x000D3B38
	private static bool HasWriteAccessToFolder(string folderPath)
	{
		try
		{
			string text = Path.Combine(folderPath, "accessCheck");
			FileStream fileStream = File.Create(text);
			if (fileStream == null)
			{
				return false;
			}
			fileStream.Close();
			File.Delete(text);
			return true;
		}
		catch
		{
		}
		return false;
	}

	// Token: 0x060020F5 RID: 8437 RVA: 0x000D5988 File Offset: 0x000D3B88
	private Profile()
	{
		global::Metro.Debug.Log("Profile paths: {0}, {1}", new object[] { this.LocalPath, this.RoamingPath });
		DailyChallenge.Instance.SignalChange += this.OnDailyChallenge;
	}

	// Token: 0x060020F6 RID: 8438 RVA: 0x000D5A1B File Offset: 0x000D3C1B
	private void OnDailyChallenge(DailyChallenge challenge)
	{
		if (challenge.State != DailyChallengeState.PollingWebsite && challenge.State != DailyChallengeState.Unavailable)
		{
			this.profileData.PruneDailyChallengeResults();
		}
	}

	// Token: 0x060020F7 RID: 8439 RVA: 0x000D5A3C File Offset: 0x000D3C3C
	public GameArchive LoadGameArchive()
	{
		if (Main.IsExpo)
		{
			return null;
		}
		BinaryReader binaryReader = null;
		if (binaryReader == null)
		{
			string text = this.ArchivePath;
			try
			{
				if (!File.Exists(text))
				{
					global::Metro.Debug.Log("Profile: Attempting to open game archive from legacy path.");
					text = Profile.GetLegacyPath(this.ArchivePath);
				}
				binaryReader = new BinaryReader(File.OpenRead(text));
				global::Metro.Debug.Log("Profile: Opened game archive at local path {0}.", new object[] { text });
			}
			catch
			{
				binaryReader = null;
				global::Metro.Debug.Log("Profile: Failed to open game archive from local path {0}.", new object[] { text });
			}
		}
		if (binaryReader == null)
		{
			return null;
		}
		GameArchive gameArchive = GameArchive.FromStream(binaryReader);
		binaryReader.Close();
		if (gameArchive != null)
		{
			if (gameArchive.City.Definition == null)
			{
				global::Metro.Debug.Log("Profile: Failed to load game archive, definition could not be found. You may have uninstalled the map.");
				return null;
			}
			global::Metro.Debug.Log("Profile: Loaded game archive.");
		}
		else
		{
			global::Metro.Debug.Log("Profile: Failed to load game archive.");
		}
		return gameArchive;
	}

	// Token: 0x060020F8 RID: 8440 RVA: 0x000D5B0C File Offset: 0x000D3D0C
	private bool SaveGameArchive(GameArchive archive)
	{
		if (Main.IsRetailDemo)
		{
			return false;
		}
		MemoryStream memoryStream = new MemoryStream();
		bool flag;
		using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
		{
			if (!archive.ToStream(binaryWriter))
			{
				flag = false;
			}
			else
			{
				memoryStream.Close();
				byte[] array = memoryStream.ToArray();
				if (this.SyncToCloud && Platform.Instance.CanStoreArchivesInCloud && Platform.Instance.WriteGameArchiveToCloud(array))
				{
					global::Metro.Debug.Log("Profile: Archived game to cloud.");
				}
				try
				{
					FileStream fileStream = File.OpenWrite(this.ArchivePath);
					if (fileStream == null)
					{
						global::Metro.Debug.Log("Profile: Failed to open archive path {0}.", new object[] { this.ArchivePath });
						return false;
					}
					fileStream.Write(array, 0, array.Length);
					fileStream.Close();
					global::Metro.Debug.Log("Profile: Archive game to local path {0}.", new object[] { this.ArchivePath });
				}
				catch (IOException ex)
				{
					global::Metro.Debug.Log("Profile: Unable to write archive.", new object[] { this.ArchivePath });
					global::Metro.Debug.Log(ex.ToString());
					return false;
				}
				flag = true;
			}
		}
		return flag;
	}

	// Token: 0x060020F9 RID: 8441 RVA: 0x000D5C2C File Offset: 0x000D3E2C
	private JSON.Dictionary LoadJSONDictionary(string path)
	{
		global::Metro.Debug.Log("Profile: Loading profile JSON '{0}'.", new object[] { path });
		string text = null;
		if (!File.Exists(path))
		{
			global::Metro.Debug.Log("Profile: Profile not found.");
			return null;
		}
		StreamReader streamReader = null;
		try
		{
			streamReader = File.OpenText(path);
		}
		catch (Exception ex)
		{
			global::Metro.Debug.Log("Profile: Failed to open.\n{0}", new object[] { ex });
			return null;
		}
		if (streamReader == null)
		{
			global::Metro.Debug.Log("Profile: Failed to open.");
			return null;
		}
		try
		{
			text = streamReader.ReadToEnd();
		}
		catch (Exception ex2)
		{
			global::Metro.Debug.Log("Profile: Failed to read.\n{0}", new object[] { ex2 });
		}
		streamReader.Close();
		if (text == null)
		{
			return null;
		}
		JSON.Dictionary dictionary = null;
		try
		{
			dictionary = JSON.ToObject(Json.Deserialize(text)) as JSON.Dictionary;
			if (dictionary == null)
			{
				global::Metro.Debug.Log("Profile: Unable to parse profile data '{0}'.", new object[] { text });
				return null;
			}
		}
		catch (Exception ex3)
		{
			global::Metro.Debug.Log("Profile: Unable to parse profile data '{0}'.\n{1}", new object[] { text, ex3 });
			return null;
		}
		return dictionary;
	}

	// Token: 0x17000836 RID: 2102
	// (get) Token: 0x060020FA RID: 8442 RVA: 0x000D5D48 File Offset: 0x000D3F48
	private string LocalPath
	{
		get
		{
			return string.Format("{0}/{1}", Application.persistentDataPath, "localProfile.json");
		}
	}

	// Token: 0x17000837 RID: 2103
	// (get) Token: 0x060020FB RID: 8443 RVA: 0x000D5D5E File Offset: 0x000D3F5E
	private string RoamingPath
	{
		get
		{
			return string.Format("{0}/{1}", Application.persistentDataPath, "profile.json");
		}
	}

	// Token: 0x17000838 RID: 2104
	// (get) Token: 0x060020FC RID: 8444 RVA: 0x000D5D74 File Offset: 0x000D3F74
	private string ArchivePath
	{
		get
		{
			return string.Format("{0}/{1}", Application.persistentDataPath, "savegame.dat");
		}
	}

	// Token: 0x060020FD RID: 8445 RVA: 0x000D5D8C File Offset: 0x000D3F8C
	private static string GetLegacyPath(string newPath)
	{
		string text = "Mini Metro";
		string text2 = "MiniMetro";
		return Profile.ReplacePathComponent(newPath, text, text2);
	}

	// Token: 0x060020FE RID: 8446 RVA: 0x000D5DB0 File Offset: 0x000D3FB0
	private static string ReplacePathComponent(string path, string componentToReplace, string newComponent)
	{
		int num = path.LastIndexOf(componentToReplace, StringComparison.InvariantCulture);
		if (num != -1)
		{
			return path.Substring(0, num) + newComponent + path.Substring(num + componentToReplace.Length);
		}
		return null;
	}

	// Token: 0x17000839 RID: 2105
	// (get) Token: 0x060020FF RID: 8447 RVA: 0x000D5DE8 File Offset: 0x000D3FE8
	public static Profile Instance
	{
		get
		{
			if (Profile.instance == null)
			{
				Profile.instance = new Profile();
			}
			return Profile.instance;
		}
	}

	// Token: 0x040015F6 RID: 5622
	private static Profile instance;

	// Token: 0x040015F7 RID: 5623
	public const string RoamingFilename = "profile.json";

	// Token: 0x040015F8 RID: 5624
	public const string LocalFilename = "localProfile.json";

	// Token: 0x040015F9 RID: 5625
	public const string ArchiveFilename = "savegame.dat";

	// Token: 0x040015FA RID: 5626
	private const string ScreenResolutionKey = "screenResolution";

	// Token: 0x040015FB RID: 5627
	private const string ScreenWindowedKey = "screenWindowed";

	// Token: 0x040015FC RID: 5628
	private const string DisplayIndexKey = "displayIndex";

	// Token: 0x040015FD RID: 5629
	private const string FxSupportKey = "fxSupport";

	// Token: 0x040015FE RID: 5630
	private const string LegacyHapticKey = "haptic";

	// Token: 0x040015FF RID: 5631
	private const string AaProfilesKey = "aaProfiles";

	// Token: 0x04001600 RID: 5632
	public const int MaxAaProfileCount = 2;

	// Token: 0x04001601 RID: 5633
	private bool hasLoadedLocal;

	// Token: 0x04001602 RID: 5634
	private int screenWidth = -1;

	// Token: 0x04001603 RID: 5635
	private int screenHeight = -1;

	// Token: 0x04001604 RID: 5636
	private int isScreenWindowed = -1;

	// Token: 0x04001605 RID: 5637
	private int displayIndex = -1;

	// Token: 0x04001606 RID: 5638
	private FxSupport fxSupport;

	// Token: 0x04001607 RID: 5639
	private bool _areLegacyHapticsDisabled;

	// Token: 0x04001608 RID: 5640
	private List<AaProfileData> aaProfiles = new List<AaProfileData>();

	// Token: 0x0400160A RID: 5642
	private ProfileData profileData = new ProfileData();

	// Token: 0x0400160B RID: 5643
	private GameArchive localSavedGame;

	// Token: 0x0400160C RID: 5644
	private List<GameArchive> foreignSavedGames = new List<GameArchive>();

	// Token: 0x0400160D RID: 5645
	private List<WeakReference> gameModeListeners = new List<WeakReference>();
}
