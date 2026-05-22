using System;
using System.Collections.Generic;
using System.Text;
using Metro;

// Token: 0x0200030F RID: 783
public class ProfileData : IStorable
{
	// Token: 0x06002101 RID: 8449 RVA: 0x000D5E10 File Offset: 0x000D4010
	public ProfileData()
	{
		this.localeId = LocaleDatabase.Instance.DefaultLocaleId;
	}

	// Token: 0x1700083A RID: 2106
	// (get) Token: 0x06002102 RID: 8450 RVA: 0x000D5E99 File Offset: 0x000D4099
	// (set) Token: 0x06002103 RID: 8451 RVA: 0x000D5EA1 File Offset: 0x000D40A1
	public DateTime UtcTimestamp { get; set; } = DateTime.MinValue;

	// Token: 0x1700083B RID: 2107
	// (get) Token: 0x06002104 RID: 8452 RVA: 0x000D5EAA File Offset: 0x000D40AA
	// (set) Token: 0x06002105 RID: 8453 RVA: 0x000D5EB2 File Offset: 0x000D40B2
	public bool IsAuthoritative { get; set; }

	// Token: 0x1700083C RID: 2108
	// (get) Token: 0x06002106 RID: 8454 RVA: 0x000D5EBB File Offset: 0x000D40BB
	// (set) Token: 0x06002107 RID: 8455 RVA: 0x000D5EC3 File Offset: 0x000D40C3
	public string PlayerId { get; set; }

	// Token: 0x06002108 RID: 8456 RVA: 0x000D5ECC File Offset: 0x000D40CC
	private void DataChanged()
	{
		if (this.isMerging)
		{
			this.mergeResult = MergeResult.Changes;
			return;
		}
		this.UtcTimestamp = DateTime.UtcNow;
	}

	// Token: 0x06002109 RID: 8457 RVA: 0x000D5EE9 File Offset: 0x000D40E9
	private T UpdateValue<T>(T oldValue, T newValue) where T : IComparable
	{
		if (newValue.CompareTo(oldValue) != 0)
		{
			this.DataChanged();
			return newValue;
		}
		return oldValue;
	}

	// Token: 0x1700083D RID: 2109
	// (get) Token: 0x0600210A RID: 8458 RVA: 0x000D5F09 File Offset: 0x000D4109
	// (set) Token: 0x0600210B RID: 8459 RVA: 0x000D5F11 File Offset: 0x000D4111
	public GameMode GameMode
	{
		get
		{
			return this.gameMode;
		}
		set
		{
			this.gameMode = this.UpdateValue<GameMode>(this.gameMode, value);
		}
	}

	// Token: 0x1700083E RID: 2110
	// (get) Token: 0x0600210C RID: 8460 RVA: 0x000D5F26 File Offset: 0x000D4126
	// (set) Token: 0x0600210D RID: 8461 RVA: 0x000D5F2E File Offset: 0x000D412E
	public bool IsNightModeOn
	{
		get
		{
			return this.nightMode;
		}
		set
		{
			this.nightMode = this.UpdateValue<bool>(this.nightMode, value);
		}
	}

	// Token: 0x1700083F RID: 2111
	// (get) Token: 0x0600210E RID: 8462 RVA: 0x000D5F43 File Offset: 0x000D4143
	// (set) Token: 0x0600210F RID: 8463 RVA: 0x000D5F4B File Offset: 0x000D414B
	public bool IsColorblindModeOn
	{
		get
		{
			return this.colorblindMode;
		}
		set
		{
			this.colorblindMode = this.UpdateValue<bool>(this.colorblindMode, value);
		}
	}

	// Token: 0x17000840 RID: 2112
	// (get) Token: 0x06002110 RID: 8464 RVA: 0x000D5F60 File Offset: 0x000D4160
	// (set) Token: 0x06002111 RID: 8465 RVA: 0x000D5F68 File Offset: 0x000D4168
	public bool IsSkippingTransitions
	{
		get
		{
			return this.skippingTransitions;
		}
		set
		{
			this.skippingTransitions = this.UpdateValue<bool>(this.skippingTransitions, value);
		}
	}

	// Token: 0x17000841 RID: 2113
	// (get) Token: 0x06002112 RID: 8466 RVA: 0x000D5F7D File Offset: 0x000D417D
	// (set) Token: 0x06002113 RID: 8467 RVA: 0x000D5F85 File Offset: 0x000D4185
	public bool IsAudioOn
	{
		get
		{
			return this.audio;
		}
		set
		{
			this.audio = this.UpdateValue<bool>(this.audio, value);
		}
	}

	// Token: 0x17000842 RID: 2114
	// (get) Token: 0x06002114 RID: 8468 RVA: 0x000D5F9A File Offset: 0x000D419A
	// (set) Token: 0x06002115 RID: 8469 RVA: 0x000D5FA7 File Offset: 0x000D41A7
	public bool AreHapticsEnabled
	{
		get
		{
			return this.LocalDeviceData.areHapticsEnabled;
		}
		set
		{
			this.LocalDeviceData.areHapticsEnabled = this.UpdateValue<bool>(this.LocalDeviceData.areHapticsEnabled, value);
		}
	}

	// Token: 0x17000843 RID: 2115
	// (get) Token: 0x06002116 RID: 8470 RVA: 0x000D5FC6 File Offset: 0x000D41C6
	// (set) Token: 0x06002117 RID: 8471 RVA: 0x000D5FCE File Offset: 0x000D41CE
	public bool IsAudioMinimal
	{
		get
		{
			return this.isAudioMinimal;
		}
		set
		{
			this.isAudioMinimal = this.UpdateValue<bool>(this.isAudioMinimal, value);
		}
	}

	// Token: 0x17000844 RID: 2116
	// (get) Token: 0x06002118 RID: 8472 RVA: 0x000D5FE3 File Offset: 0x000D41E3
	// (set) Token: 0x06002119 RID: 8473 RVA: 0x000D5FEB File Offset: 0x000D41EB
	public int Volume
	{
		get
		{
			return this.volume;
		}
		set
		{
			this.volume = this.UpdateValue<int>(this.volume, value);
		}
	}

	// Token: 0x17000845 RID: 2117
	// (get) Token: 0x0600211A RID: 8474 RVA: 0x000D6000 File Offset: 0x000D4200
	// (set) Token: 0x0600211B RID: 8475 RVA: 0x000D6008 File Offset: 0x000D4208
	public bool IsAssetPanelLocked
	{
		get
		{
			return this.assetPanelLocked;
		}
		set
		{
			this.assetPanelLocked = this.UpdateValue<bool>(this.assetPanelLocked, value);
		}
	}

	// Token: 0x17000846 RID: 2118
	// (get) Token: 0x0600211C RID: 8476 RVA: 0x000D601D File Offset: 0x000D421D
	// (set) Token: 0x0600211D RID: 8477 RVA: 0x000D6025 File Offset: 0x000D4225
	public bool ShowFriends
	{
		get
		{
			return this.showFriends;
		}
		set
		{
			this.showFriends = this.UpdateValue<bool>(this.showFriends, value);
		}
	}

	// Token: 0x17000847 RID: 2119
	// (get) Token: 0x0600211E RID: 8478 RVA: 0x000D603A File Offset: 0x000D423A
	// (set) Token: 0x0600211F RID: 8479 RVA: 0x000D6042 File Offset: 0x000D4242
	public bool HasPlayedTutorial
	{
		get
		{
			return this.hasPlayedTutorial;
		}
		set
		{
			this.hasPlayedTutorial = this.UpdateValue<bool>(this.hasPlayedTutorial, value);
		}
	}

	// Token: 0x17000848 RID: 2120
	// (get) Token: 0x06002120 RID: 8480 RVA: 0x000D6057 File Offset: 0x000D4257
	// (set) Token: 0x06002121 RID: 8481 RVA: 0x000D605F File Offset: 0x000D425F
	public string LocaleId
	{
		get
		{
			return this.localeId;
		}
		set
		{
			if (this.localeId == null)
			{
				this.localeId = value;
				this.DataChanged();
				return;
			}
			if (value != null)
			{
				this.localeId = this.UpdateValue<string>(this.localeId, value);
			}
		}
	}

	// Token: 0x17000849 RID: 2121
	// (get) Token: 0x06002122 RID: 8482 RVA: 0x000D608D File Offset: 0x000D428D
	// (set) Token: 0x06002123 RID: 8483 RVA: 0x000D6095 File Offset: 0x000D4295
	public ulong LastVersionRated
	{
		get
		{
			return this.lastVersionRated;
		}
		set
		{
			this.lastVersionRated = this.UpdateValue<ulong>(this.lastVersionRated, value);
		}
	}

	// Token: 0x1700084A RID: 2122
	// (get) Token: 0x06002124 RID: 8484 RVA: 0x000D60AA File Offset: 0x000D42AA
	// (set) Token: 0x06002125 RID: 8485 RVA: 0x000D60B2 File Offset: 0x000D42B2
	public int NumGamesSinceRatingRequest
	{
		get
		{
			return this.numGamesSinceRatingRequest;
		}
		set
		{
			this.numGamesSinceRatingRequest = this.UpdateValue<int>(this.numGamesSinceRatingRequest, value);
		}
	}

	// Token: 0x1700084B RID: 2123
	// (get) Token: 0x06002126 RID: 8486 RVA: 0x000D60C7 File Offset: 0x000D42C7
	// (set) Token: 0x06002127 RID: 8487 RVA: 0x000D60CF File Offset: 0x000D42CF
	public int NumGamesThatPassRatingCheck
	{
		get
		{
			return this.numGamesThatPassRatingCheck;
		}
		set
		{
			this.numGamesThatPassRatingCheck = this.UpdateValue<int>(this.numGamesThatPassRatingCheck, value);
		}
	}

	// Token: 0x06002128 RID: 8488 RVA: 0x000D60E4 File Offset: 0x000D42E4
	public bool HasMessageBeenViewed(int messageId)
	{
		for (int i = 0; i < this.viewedMessages.Count; i++)
		{
			if (this.viewedMessages[i] == messageId)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002129 RID: 8489 RVA: 0x000D6119 File Offset: 0x000D4319
	public void MessageViewed(int messageId)
	{
		if (!this.HasMessageBeenViewed(messageId))
		{
			this.viewedMessages.Add(messageId);
			this.DataChanged();
		}
	}

	// Token: 0x0600212A RID: 8490 RVA: 0x000D6136 File Offset: 0x000D4336
	public bool IsTipRequired(Type tipType)
	{
		return !this.tips.ContainsKey(tipType) || !this.tips[tipType];
	}

	// Token: 0x0600212B RID: 8491 RVA: 0x000D6157 File Offset: 0x000D4357
	public bool SetTipRequired(Type tipType, bool isRequired)
	{
		if (this.tips.ContainsKey(tipType) && this.tips[tipType] == !isRequired)
		{
			return false;
		}
		this.tips[tipType] = !isRequired;
		this.DataChanged();
		return true;
	}

	// Token: 0x0600212C RID: 8492 RVA: 0x000D6192 File Offset: 0x000D4392
	public void ResetTips()
	{
		if (this.tips.Count == 0)
		{
			return;
		}
		this.tips.Clear();
		this.DataChanged();
	}

	// Token: 0x0600212D RID: 8493 RVA: 0x000D61B3 File Offset: 0x000D43B3
	public bool HasAssetBeenChosen(AssetType asset)
	{
		return this.chosenAssets.ContainsKey(asset) && this.chosenAssets[asset];
	}

	// Token: 0x0600212E RID: 8494 RVA: 0x000D61D1 File Offset: 0x000D43D1
	public void SetAssetChosen(AssetType asset)
	{
		if (!this.chosenAssets.ContainsKey(asset) || !this.chosenAssets[asset])
		{
			this.chosenAssets[asset] = true;
			this.DataChanged();
		}
	}

	// Token: 0x0600212F RID: 8495 RVA: 0x000D6202 File Offset: 0x000D4402
	public void ResetChosenAssets()
	{
		if (this.chosenAssets.Count == 0)
		{
			return;
		}
		this.chosenAssets.Clear();
		this.DataChanged();
	}

	// Token: 0x06002130 RID: 8496 RVA: 0x000D6224 File Offset: 0x000D4424
	public CityProfile GetCityProfile(string cityId)
	{
		if (this.cities.ContainsKey(cityId))
		{
			return this.cities[cityId];
		}
		CityProfile cityProfile = new CityProfile();
		this.cities[cityId] = cityProfile;
		return cityProfile;
	}

	// Token: 0x06002131 RID: 8497 RVA: 0x000D6260 File Offset: 0x000D4460
	public MergeResult Merge(ProfileData other)
	{
		Debug.Log("ProfileData: Merging profile from {0} with ours from {1}.", new object[] { this.UtcTimestamp, other.UtcTimestamp });
		this.mergeResult = MergeResult.NoChanges;
		if ((!this.IsAuthoritative || other.IsAuthoritative) && other.sourceDictionary != null)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (string text in other.sourceDictionary.Keys)
			{
				dictionary.Add(text, other.sourceDictionary[text]);
			}
			this.sourceDictionary = new JSON.Dictionary(dictionary);
		}
		this.isMerging = true;
		if (!string.IsNullOrEmpty(other.PlayerId))
		{
			if (!string.IsNullOrEmpty(this.PlayerId) && this.PlayerId != other.PlayerId)
			{
				Debug.LogWarning("Oh oh! Merging in a profile with player id {0} on top of existing player id {1}.", new object[] { other.PlayerId, this.PlayerId });
				return MergeResult.NoChanges;
			}
			this.PlayerId = other.PlayerId;
		}
		this.LocaleId = this.ChooseLatest<string>(this.localeId, other.localeId, other.UtcTimestamp);
		this.GameMode = this.ChooseLatest<GameMode>(this.gameMode, other.gameMode, other.UtcTimestamp);
		this.IsNightModeOn = this.ChooseLatest<bool>(this.nightMode, other.nightMode, other.UtcTimestamp);
		this.IsColorblindModeOn = this.ChooseLatest<bool>(this.colorblindMode, other.colorblindMode, other.UtcTimestamp);
		this.IsSkippingTransitions = this.ChooseLatest<bool>(this.skippingTransitions, other.skippingTransitions, other.UtcTimestamp);
		this.IsAudioOn = this.ChooseLatest<bool>(this.audio, other.audio, other.UtcTimestamp);
		this.IsAudioMinimal = this.ChooseLatest<bool>(this.isAudioMinimal, other.isAudioMinimal, other.UtcTimestamp);
		this.Volume = this.ChooseLatest<int>(this.volume, other.volume, other.UtcTimestamp);
		this.IsAssetPanelLocked = this.ChooseLatest<bool>(this.assetPanelLocked, other.assetPanelLocked, other.UtcTimestamp);
		this.ShowFriends = this.ChooseLatest<bool>(this.showFriends, other.showFriends, other.UtcTimestamp);
		this.HasPlayedTutorial |= other.hasPlayedTutorial;
		this.LastVersionRated = this.ChooseMax<ulong>(this.lastVersionRated, other.lastVersionRated);
		this.NumGamesSinceRatingRequest = this.ChooseMax<int>(this.numGamesSinceRatingRequest, other.numGamesSinceRatingRequest);
		this.NumGamesThatPassRatingCheck = this.ChooseMax<int>(this.numGamesThatPassRatingCheck, other.numGamesThatPassRatingCheck);
		foreach (KeyValuePair<Type, bool> keyValuePair in other.tips)
		{
			if (keyValuePair.Value)
			{
				this.SetTipRequired(keyValuePair.Key, false);
			}
		}
		foreach (KeyValuePair<AssetType, bool> keyValuePair2 in other.chosenAssets)
		{
			if (keyValuePair2.Value)
			{
				this.SetAssetChosen(keyValuePair2.Key);
			}
		}
		foreach (KeyValuePair<string, CityProfile> keyValuePair3 in other.cities)
		{
			CityProfile cityProfile = this.GetCityProfile(keyValuePair3.Key);
			CityProfile value = keyValuePair3.Value;
			if (cityProfile.Merge(value) == MergeResult.Changes)
			{
				this.mergeResult = MergeResult.Changes;
			}
		}
		foreach (KeyValuePair<string, DailyChallengeResult> keyValuePair4 in other.dailyChallengeResults)
		{
			if (this.dailyChallengeResults.ContainsKey(keyValuePair4.Key))
			{
				if (this.dailyChallengeResults[keyValuePair4.Key].Merge(keyValuePair4.Value) == MergeResult.Changes)
				{
					this.mergeResult = MergeResult.Changes;
				}
			}
			else
			{
				this.dailyChallengeResults[keyValuePair4.Key] = keyValuePair4.Value;
				this.mergeResult = MergeResult.Changes;
			}
		}
		this.PruneDailyChallengeResults();
		foreach (Achievement achievement in other.achievements)
		{
			Achievement orCreateAchievement = this.GetOrCreateAchievement(achievement.Id);
			Achievement achievement2 = achievement;
			if (orCreateAchievement.Merge(achievement2) == MergeResult.Changes)
			{
				this.mergeResult = MergeResult.Changes;
			}
		}
		foreach (int num in other.viewedMessages)
		{
			this.MessageViewed(num);
		}
		if (this.cities.Count > 0)
		{
			this.HasPlayedTutorial = true;
		}
		foreach (string text2 in other.deviceSpecificData.Keys)
		{
			DeviceProfileData deviceProfileData = other.deviceSpecificData[text2];
			DeviceProfileData deviceData = this.GetDeviceData(text2);
			deviceData.areHapticsEnabled = this.ChooseLatest<bool>(deviceData.areHapticsEnabled, deviceProfileData.areHapticsEnabled, other.UtcTimestamp);
		}
		this.isMerging = false;
		if (this.mergeResult == MergeResult.Changes && other.UtcTimestamp > this.UtcTimestamp)
		{
			this.UtcTimestamp = other.UtcTimestamp;
		}
		return this.mergeResult;
	}

	// Token: 0x06002132 RID: 8498 RVA: 0x000D6824 File Offset: 0x000D4A24
	public void AddDailyChallengeResult(string leaderboardId, int score, int dayCount)
	{
		this.dailyChallengeResults[leaderboardId] = new DailyChallengeResult(score, dayCount);
		this.PruneDailyChallengeResults();
		this.DataChanged();
	}

	// Token: 0x06002133 RID: 8499 RVA: 0x000D6848 File Offset: 0x000D4A48
	public DailyChallengeResult GetDailyChallengeResult(string leaderboardId)
	{
		DailyChallengeResult dailyChallengeResult;
		if (this.dailyChallengeResults.TryGetValue(leaderboardId, out dailyChallengeResult) && dailyChallengeResult.Score > 0)
		{
			return dailyChallengeResult;
		}
		return null;
	}

	// Token: 0x06002134 RID: 8500 RVA: 0x000D6874 File Offset: 0x000D4A74
	public void PruneDailyChallengeResults()
	{
		if (this.dailyChallengeResults.Count > 14)
		{
			List<string> list = new List<string>();
			foreach (string text in this.dailyChallengeResults.Keys)
			{
				list.Add(text.ToString());
			}
			list.Sort();
			list.Reverse();
			for (int i = 14; i < list.Count; i++)
			{
				this.dailyChallengeResults.Remove(list[i]);
			}
		}
		if (DailyChallenge.Instance.IsChallengeLoaded)
		{
			List<string> list2 = null;
			string dailyChallengeId = DailyChallenge.Instance.CurrentLeaderboard.DailyChallengeId;
			foreach (string text2 in this.dailyChallengeResults.Keys)
			{
				if (text2.CompareTo(dailyChallengeId) > 0)
				{
					if (list2 == null)
					{
						list2 = new List<string>();
					}
					list2.Add(text2);
				}
			}
			if (list2 != null)
			{
				foreach (string text3 in list2)
				{
					this.dailyChallengeResults.Remove(text3);
				}
			}
		}
	}

	// Token: 0x06002135 RID: 8501 RVA: 0x000D69E8 File Offset: 0x000D4BE8
	public void CompleteAchievement(string achievementId, bool markAsNewlyUnlocked = true, bool ignoreHidden = false)
	{
		Achievement orCreateAchievement = this.GetOrCreateAchievement(achievementId);
		if (!orCreateAchievement.IsComplete(false))
		{
			Debug.Log("Profile: Completing achievement {0} locally.", new object[] { achievementId });
			List<List<CityDefinition>> list = new List<List<CityDefinition>>();
			for (int i = 0; i < 4; i++)
			{
				list.Add(orCreateAchievement.Definition.GetDependentCities((GameMode)i));
				int j = 0;
				while (j < list[i].Count)
				{
					if (list[i][j].IsUnlocked((GameMode)i))
					{
						list[i].RemoveAt(j);
					}
					else
					{
						j++;
					}
				}
			}
			orCreateAchievement.SetComplete(true, ignoreHidden);
			if (markAsNewlyUnlocked)
			{
				for (int k = 0; k < 4; k++)
				{
					for (int l = 0; l < list[k].Count; l++)
					{
						if (list[k][l].IsUnlocked((GameMode)k))
						{
							this.GetCityProfile(list[k][l].Id).SetNewlyUnlocked((GameMode)k, true);
						}
					}
				}
			}
			this.DataChanged();
		}
		if (!orCreateAchievement.IsAwardedOnPlatform && !orCreateAchievement.Definition.IsUgc)
		{
			Debug.Log("Profile: Completing achievement {0} remotely.", new object[] { achievementId });
			orCreateAchievement.IsAwardedOnPlatform = Platform.Instance.CompleteAchievement(orCreateAchievement, markAsNewlyUnlocked);
		}
	}

	// Token: 0x06002136 RID: 8502 RVA: 0x000D6B30 File Offset: 0x000D4D30
	public bool IsAchievementCompleted(string achievementId, bool ignoreHidden = false)
	{
		Achievement achievement = this.GetAchievement(achievementId);
		return achievement != null && achievement.IsComplete(ignoreHidden);
	}

	// Token: 0x06002137 RID: 8503 RVA: 0x000D6B54 File Offset: 0x000D4D54
	public Achievement GetAchievement(string achievementId)
	{
		Achievement achievement = null;
		for (int i = 0; i < this.achievements.Count; i++)
		{
			if (this.achievements[i].Id == achievementId)
			{
				achievement = this.achievements[i];
				break;
			}
		}
		return achievement;
	}

	// Token: 0x06002138 RID: 8504 RVA: 0x000D6BA4 File Offset: 0x000D4DA4
	public Achievement GetOrCreateAchievement(string achievementId)
	{
		Achievement achievement = this.GetAchievement(achievementId);
		if (achievement == null)
		{
			achievement = new Achievement(achievementId);
			this.achievements.Add(achievement);
		}
		return achievement;
	}

	// Token: 0x06002139 RID: 8505 RVA: 0x000D6BD0 File Offset: 0x000D4DD0
	public void RecordGame(string cityId, GameMode mode, int numTrips, int peakAverageTrips, int duration, int playTime)
	{
		CityProfile cityProfile = this.GetCityProfile(cityId);
		if (cityProfile == null)
		{
			return;
		}
		if (cityProfile.GetStatistics(mode).RecordGame(numTrips, peakAverageTrips, duration, playTime) == MergeResult.Changes)
		{
			this.DataChanged();
		}
	}

	// Token: 0x0600213A RID: 8506 RVA: 0x000D6C08 File Offset: 0x000D4E08
	public Dictionary<string, object> ToDictionary()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (this.sourceDictionary != null)
		{
			foreach (string text in this.sourceDictionary.Keys)
			{
				dictionary[text] = this.sourceDictionary[text];
			}
		}
		if (!string.IsNullOrEmpty(this.PlayerId))
		{
			dictionary["playerId"] = this.PlayerId;
		}
		dictionary["utcTimestamp"] = this.UtcTimestamp.ToBinary().ToString();
		dictionary["mode"] = (int)this.GameMode;
		dictionary["nightMode"] = this.IsNightModeOn;
		dictionary["colorblindMode"] = this.IsColorblindModeOn;
		dictionary["skippingTransitions"] = this.IsSkippingTransitions;
		dictionary["audio"] = this.IsAudioOn;
		dictionary["audioMinimal"] = this.IsAudioMinimal;
		dictionary["volume"] = this.Volume;
		dictionary["assetPanelLocked"] = this.IsAssetPanelLocked;
		dictionary["friends"] = this.ShowFriends;
		dictionary["tutorial"] = this.HasPlayedTutorial;
		dictionary["version"] = global::Version.Name;
		dictionary["locale"] = this.LocaleId;
		dictionary["lastVersionRated"] = this.LastVersionRated.ToString();
		dictionary["numGamesSinceRatingRequest"] = this.NumGamesSinceRatingRequest;
		dictionary["numGamesThatPassRatingCheck"] = this.NumGamesThatPassRatingCheck;
		Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
		foreach (KeyValuePair<Type, bool> keyValuePair in this.tips)
		{
			dictionary2[keyValuePair.Key.ToString()] = (keyValuePair.Value ? 1 : 0);
		}
		dictionary["tips"] = dictionary2;
		Dictionary<string, object> dictionary3 = new Dictionary<string, object>();
		foreach (KeyValuePair<AssetType, bool> keyValuePair2 in this.chosenAssets)
		{
			dictionary3[keyValuePair2.Key.ToString()] = (keyValuePair2.Value ? 1 : 0);
		}
		dictionary["assets"] = dictionary3;
		if (this.cities.Count > 0)
		{
			Dictionary<string, object> dictionary4 = new Dictionary<string, object>();
			foreach (KeyValuePair<string, CityProfile> keyValuePair3 in this.cities)
			{
				dictionary4[keyValuePair3.Key] = keyValuePair3.Value.ToJSON();
			}
			dictionary["cities"] = dictionary4;
		}
		List<object> list = new List<object>();
		foreach (Achievement achievement in this.achievements)
		{
			list.Add(achievement.ToJSON());
		}
		dictionary["achievements"] = list;
		if (this.dailyChallengeResults.Count > 0)
		{
			Dictionary<string, object> dictionary5 = new Dictionary<string, object>();
			foreach (KeyValuePair<string, DailyChallengeResult> keyValuePair4 in this.dailyChallengeResults)
			{
				dictionary5[keyValuePair4.Key.ToString()] = keyValuePair4.Value.ToJSON();
			}
			dictionary["challenges"] = dictionary5;
		}
		List<object> list2 = new List<object>();
		foreach (int num in this.viewedMessages)
		{
			list2.Add(num);
		}
		dictionary["viewedMessages"] = list2;
		Dictionary<string, bool> dictionary6 = new Dictionary<string, bool>();
		foreach (string text2 in this.deviceSpecificData.Keys)
		{
			DeviceProfileData deviceData = this.GetDeviceData(text2);
			dictionary6[text2] = deviceData.areHapticsEnabled;
		}
		if (dictionary6.Count > 0)
		{
			dictionary["haptic"] = dictionary6;
		}
		return dictionary;
	}

	// Token: 0x0600213B RID: 8507 RVA: 0x000D7120 File Offset: 0x000D5320
	public static ProfileData FromJSON(byte[] profileDictionaryData)
	{
		try
		{
			JSON.Dictionary dictionary = JSON.ToObject(Json.Deserialize(Encoding.Unicode.GetString(profileDictionaryData))) as JSON.Dictionary;
			if (dictionary != null)
			{
				return ProfileData.FromJSON(dictionary);
			}
		}
		catch (Exception ex)
		{
			Debug.Log("ProfileData: Unable to parse profile.\n{0}", new object[] { ex });
		}
		return null;
	}

	// Token: 0x0600213C RID: 8508 RVA: 0x000D7180 File Offset: 0x000D5380
	public static ProfileData FromJSON(JSON.Dictionary profileDictionary)
	{
		return new ProfileData(profileDictionary);
	}

	// Token: 0x0600213D RID: 8509 RVA: 0x000D7188 File Offset: 0x000D5388
	private void LoadTip(JSON.Dictionary tipsDictionary, Type tipType)
	{
		if (tipsDictionary.ContainsKey(tipType.ToString()))
		{
			this.tips[tipType] = tipsDictionary.GetInt(tipType.ToString(), 0) > 0;
		}
	}

	// Token: 0x0600213E RID: 8510 RVA: 0x000D71B4 File Offset: 0x000D53B4
	private void LoadChosenAsset(JSON.Dictionary chosenAssetsDictionary, AssetType assetType)
	{
		if (chosenAssetsDictionary.ContainsKey(assetType.ToString()))
		{
			this.chosenAssets[assetType] = chosenAssetsDictionary.GetInt(assetType.ToString(), 0) > 0;
		}
	}

	// Token: 0x0600213F RID: 8511 RVA: 0x000D71F0 File Offset: 0x000D53F0
	private ProfileData(JSON.Dictionary profileDictionary)
	{
		this.sourceDictionary = profileDictionary;
		if (profileDictionary.ContainsKey("playerId"))
		{
			this.PlayerId = profileDictionary.GetString("playerId");
		}
		if (profileDictionary.ContainsKey("mode"))
		{
			this.gameMode = (GameMode)profileDictionary.GetInt("mode", 0);
			if (!Main.IsModeSupported(this.gameMode))
			{
				this.gameMode = GameMode.CLASSIC;
			}
		}
		if (profileDictionary.ContainsKey("nightMode"))
		{
			this.nightMode = profileDictionary.GetBool("nightMode");
		}
		if (profileDictionary.ContainsKey("colorblindMode"))
		{
			this.colorblindMode = profileDictionary.GetBool("colorblindMode");
		}
		if (profileDictionary.ContainsKey("skippingTransitions"))
		{
			this.skippingTransitions = profileDictionary.GetBool("skippingTransitions");
		}
		if (profileDictionary.ContainsKey("audio"))
		{
			this.audio = profileDictionary.GetBool("audio");
		}
		if (profileDictionary.ContainsKey("audioMinimal"))
		{
			this.isAudioMinimal = profileDictionary.GetBool("audioMinimal");
		}
		if (profileDictionary.ContainsKey("volume"))
		{
			this.volume = profileDictionary.GetInt("volume", 1);
		}
		if (profileDictionary.ContainsKey("assetPanelLocked"))
		{
			this.assetPanelLocked = profileDictionary.GetBool("assetPanelLocked");
		}
		if (profileDictionary.ContainsKey("friends"))
		{
			this.showFriends = profileDictionary.GetBool("friends");
		}
		if (Main.IsLocaleSettingManual && profileDictionary.ContainsKey("locale"))
		{
			string @string = profileDictionary.GetString("locale");
			if (!string.IsNullOrEmpty(@string))
			{
				this.localeId = @string;
			}
		}
		if (profileDictionary.ContainsKey("lastVersionRated") && !ulong.TryParse(profileDictionary.GetString("lastVersionRated"), out this.lastVersionRated))
		{
			this.lastVersionRated = 0UL;
		}
		if (profileDictionary.ContainsKey("numGamesSinceRatingRequest"))
		{
			this.numGamesSinceRatingRequest = profileDictionary.GetInt("numGamesSinceRatingRequest", 0);
		}
		if (profileDictionary.ContainsKey("numGamesThatPassRatingCheck"))
		{
			this.numGamesThatPassRatingCheck = profileDictionary.GetInt("numGamesThatPassRatingCheck", 0);
		}
		if (profileDictionary.ContainsKey("viewedMessages"))
		{
			JSON.Array array = profileDictionary.GetArray("viewedMessages");
			for (int i = 0; i < array.Count; i++)
			{
				this.viewedMessages.Add(array.GetInt(i));
			}
		}
		if (profileDictionary.ContainsKey("tutorial"))
		{
			this.hasPlayedTutorial = profileDictionary.GetBool("tutorial");
		}
		JSON.Dictionary dictionary = profileDictionary.GetDictionary("tips");
		if (dictionary != null)
		{
			this.LoadTip(dictionary, BuildLinkTip.Type);
			this.LoadTip(dictionary, DuplicateStationTip.Type);
			this.LoadTip(dictionary, ExtendLineTip.Type);
			this.LoadTip(dictionary, NoCrossingTip.Type);
			this.LoadTip(dictionary, NoLineTip.Type);
			this.LoadTip(dictionary, PlaceUpgradeTip.Type);
			this.LoadTip(dictionary, MiddleEditTip.Type);
			this.LoadTip(dictionary, ExtremeTip.Type);
			this.LoadTip(dictionary, EfficiencyTip.Type);
			this.LoadTip(dictionary, DailyChallengeTip.Type);
			this.LoadTip(dictionary, SandboxTip.Type);
			this.LoadTip(dictionary, SandboxEditButtonTip.Type);
			this.LoadTip(dictionary, SandboxAddStationTip.Type);
			this.LoadTip(dictionary, SandboxAddStationTip.Type);
			this.LoadTip(dictionary, SandboxEditLineTip.Type);
			this.LoadTip(dictionary, FAQTip.Type);
			this.LoadTip(dictionary, AchievementModeIconTip.Type);
			this.LoadTip(dictionary, AchievementModeTip.Type);
			this.LoadTip(dictionary, AmbiguousStationTip.Type);
		}
		JSON.Dictionary dictionary2 = profileDictionary.GetDictionary("assets");
		if (dictionary2 != null)
		{
			this.LoadChosenAsset(dictionary2, AssetType.Locomotive);
			this.LoadChosenAsset(dictionary2, AssetType.Shinkansen);
			this.LoadChosenAsset(dictionary2, AssetType.Line);
			this.LoadChosenAsset(dictionary2, AssetType.Carriage);
			this.LoadChosenAsset(dictionary2, AssetType.Crossing);
			this.LoadChosenAsset(dictionary2, AssetType.Interchange);
		}
		JSON.Dictionary dictionary3 = profileDictionary.GetDictionary("cities");
		if (dictionary3 != null)
		{
			foreach (string text in dictionary3.Keys)
			{
				this.LoadCityProfile(dictionary3, text);
			}
		}
		JSON.Array array2 = profileDictionary.GetArray("achievements");
		if (array2 != null)
		{
			for (int j = 0; j < array2.Count; j++)
			{
				Achievement achievement = Achievement.FromJSON(array2.GetDictionary(j));
				if (achievement != null)
				{
					this.achievements.Add(achievement);
				}
			}
		}
		JSON.Dictionary dictionary4 = profileDictionary.GetDictionary("challenges");
		if (dictionary4 != null)
		{
			foreach (string text2 in dictionary4.Keys)
			{
				this.dailyChallengeResults[text2] = DailyChallengeResult.FromJSON(dictionary4.GetDictionary(text2));
			}
		}
		JSON.Dictionary dictionary5 = profileDictionary.GetDictionary("haptic");
		if (dictionary5 != null)
		{
			foreach (string text3 in dictionary5.Keys)
			{
				this.GetDeviceData(text3).areHapticsEnabled = dictionary5.GetBool(text3);
			}
		}
		if (this.cities.Count > 0)
		{
			this.hasPlayedTutorial = true;
		}
		if (profileDictionary.ContainsKey("utcTimestamp"))
		{
			try
			{
				long num = Convert.ToInt64(profileDictionary.GetString("utcTimestamp"));
				this.UtcTimestamp = DateTime.FromBinary(num);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Could not parse timestamp! {0}", new object[] { ex.ToString() });
			}
		}
	}

	// Token: 0x06002140 RID: 8512 RVA: 0x000D77C0 File Offset: 0x000D59C0
	private bool LoadCityProfile(JSON.Dictionary jsonCities, string cityId)
	{
		JSON.Dictionary dictionary = jsonCities.GetDictionary(cityId);
		if (dictionary == null)
		{
			return false;
		}
		CityProfile cityProfile = CityProfile.FromJSON(dictionary);
		if (cityProfile == null)
		{
			return false;
		}
		this.cities[cityId] = cityProfile;
		return true;
	}

	// Token: 0x1700084C RID: 2124
	// (get) Token: 0x06002141 RID: 8513 RVA: 0x000D77F4 File Offset: 0x000D59F4
	private DeviceProfileData LocalDeviceData
	{
		get
		{
			return this.GetDeviceData(Device.Id);
		}
	}

	// Token: 0x06002142 RID: 8514 RVA: 0x000D7804 File Offset: 0x000D5A04
	private DeviceProfileData GetDeviceData(string deviceId)
	{
		DeviceProfileData deviceProfileData;
		if (this.deviceSpecificData.TryGetValue(deviceId, out deviceProfileData))
		{
			return deviceProfileData;
		}
		DeviceProfileData deviceProfileData2 = new DeviceProfileData();
		this.deviceSpecificData.Add(deviceId, deviceProfileData2);
		return deviceProfileData2;
	}

	// Token: 0x06002143 RID: 8515 RVA: 0x000D7837 File Offset: 0x000D5A37
	private T ChooseLatest<T>(T ours, T theirs, DateTime theirTimestamp)
	{
		if (!(this.UtcTimestamp >= theirTimestamp))
		{
			return theirs;
		}
		return ours;
	}

	// Token: 0x06002144 RID: 8516 RVA: 0x000D784A File Offset: 0x000D5A4A
	private T ChooseMax<T>(T ours, T theirs) where T : IComparable
	{
		if (ours.CompareTo(theirs) < 0)
		{
			return theirs;
		}
		return ours;
	}

	// Token: 0x04001614 RID: 5652
	private const string PlayerIdKey = "playerId";

	// Token: 0x04001615 RID: 5653
	private const string TimestampKey = "utcTimestamp";

	// Token: 0x04001616 RID: 5654
	private const string GameModeKey = "mode";

	// Token: 0x04001617 RID: 5655
	private const string NightModeKey = "nightMode";

	// Token: 0x04001618 RID: 5656
	private const string ColorblindModeKey = "colorblindMode";

	// Token: 0x04001619 RID: 5657
	private const string SkipTransitionsKey = "skippingTransitions";

	// Token: 0x0400161A RID: 5658
	private const string AudioKey = "audio";

	// Token: 0x0400161B RID: 5659
	private const string AudioMinimalKey = "audioMinimal";

	// Token: 0x0400161C RID: 5660
	private const string VolumeKey = "volume";

	// Token: 0x0400161D RID: 5661
	private const string AssetPanelLockedKey = "assetPanelLocked";

	// Token: 0x0400161E RID: 5662
	private const string ShowFriendsKey = "friends";

	// Token: 0x0400161F RID: 5663
	private const string LocaleKey = "locale";

	// Token: 0x04001620 RID: 5664
	private const string TipsKey = "tips";

	// Token: 0x04001621 RID: 5665
	private const string ChosenAssetsKey = "assets";

	// Token: 0x04001622 RID: 5666
	private const string CitiesKey = "cities";

	// Token: 0x04001623 RID: 5667
	private const string AchievementsKey = "achievements";

	// Token: 0x04001624 RID: 5668
	private const string ChallengesKey = "challenges";

	// Token: 0x04001625 RID: 5669
	private const string TutorialKey = "tutorial";

	// Token: 0x04001626 RID: 5670
	private const string VersionKey = "version";

	// Token: 0x04001627 RID: 5671
	private const string LastVersionRatedKey = "lastVersionRated";

	// Token: 0x04001628 RID: 5672
	private const string NumGamesSinceRatingRequestKey = "numGamesSinceRatingRequest";

	// Token: 0x04001629 RID: 5673
	private const string NumGamesThatPassRatingCheckKey = "numGamesThatPassRatingCheck";

	// Token: 0x0400162A RID: 5674
	private const string ViewedMessagesKey = "viewedMessages";

	// Token: 0x0400162B RID: 5675
	private const string HapticKey = "haptic";

	// Token: 0x0400162C RID: 5676
	private JSON.Dictionary sourceDictionary;

	// Token: 0x0400162D RID: 5677
	private GameMode gameMode;

	// Token: 0x0400162E RID: 5678
	private string localeId;

	// Token: 0x0400162F RID: 5679
	private bool nightMode;

	// Token: 0x04001630 RID: 5680
	private bool colorblindMode;

	// Token: 0x04001631 RID: 5681
	private bool skippingTransitions;

	// Token: 0x04001632 RID: 5682
	private bool audio = true;

	// Token: 0x04001633 RID: 5683
	private bool isAudioMinimal;

	// Token: 0x04001634 RID: 5684
	private int volume = 1;

	// Token: 0x04001635 RID: 5685
	private bool assetPanelLocked;

	// Token: 0x04001636 RID: 5686
	private bool showFriends;

	// Token: 0x04001637 RID: 5687
	private bool hasPlayedTutorial;

	// Token: 0x04001638 RID: 5688
	private ulong lastVersionRated;

	// Token: 0x04001639 RID: 5689
	private int numGamesSinceRatingRequest;

	// Token: 0x0400163A RID: 5690
	private int numGamesThatPassRatingCheck;

	// Token: 0x0400163B RID: 5691
	private List<int> viewedMessages = new List<int>();

	// Token: 0x0400163C RID: 5692
	private Dictionary<Type, bool> tips = new Dictionary<Type, bool>();

	// Token: 0x0400163D RID: 5693
	private Dictionary<AssetType, bool> chosenAssets = new Dictionary<AssetType, bool>();

	// Token: 0x0400163E RID: 5694
	private Dictionary<string, CityProfile> cities = new Dictionary<string, CityProfile>();

	// Token: 0x0400163F RID: 5695
	private Dictionary<string, DailyChallengeResult> dailyChallengeResults = new Dictionary<string, DailyChallengeResult>();

	// Token: 0x04001640 RID: 5696
	private List<Achievement> achievements = new List<Achievement>();

	// Token: 0x04001641 RID: 5697
	private Dictionary<string, DeviceProfileData> deviceSpecificData = new Dictionary<string, DeviceProfileData>();

	// Token: 0x04001642 RID: 5698
	private bool isMerging;

	// Token: 0x04001643 RID: 5699
	private MergeResult mergeResult;

	// Token: 0x04001644 RID: 5700
	private const int DailyChallengeHistorySize = 14;
}
