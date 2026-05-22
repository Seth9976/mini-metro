using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Metro;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x02000168 RID: 360
public class DailyChallenge : ILocalized
{
	// Token: 0x170004AD RID: 1197
	// (get) Token: 0x0600105A RID: 4186 RVA: 0x0005E15A File Offset: 0x0005C35A
	public static DailyChallenge Instance
	{
		get
		{
			if (DailyChallenge.instance == null)
			{
				DailyChallenge.instance = new DailyChallenge();
			}
			return DailyChallenge.instance;
		}
	}

	// Token: 0x0600105B RID: 4187 RVA: 0x0005E172 File Offset: 0x0005C372
	public DailyChallenge()
	{
		LocaleDatabase.Instance.AddLocalizedObject(this);
	}

	// Token: 0x14000009 RID: 9
	// (add) Token: 0x0600105C RID: 4188 RVA: 0x0005E1B0 File Offset: 0x0005C3B0
	// (remove) Token: 0x0600105D RID: 4189 RVA: 0x0005E1E8 File Offset: 0x0005C3E8
	public event DailyChallenge.SignalDelegate SignalChange;

	// Token: 0x170004AE RID: 1198
	// (get) Token: 0x0600105E RID: 4190 RVA: 0x0005E21D File Offset: 0x0005C41D
	// (set) Token: 0x0600105F RID: 4191 RVA: 0x0005E225 File Offset: 0x0005C425
	public DailyChallengeState State
	{
		get
		{
			return this.state;
		}
		private set
		{
			global::Metro.Debug.Log("DailyChallenge: State = {0}", new object[] { value });
			if (this.state != value)
			{
				this.state = value;
				if (this.SignalChange != null)
				{
					this.SignalChange(this);
				}
			}
		}
	}

	// Token: 0x170004AF RID: 1199
	// (get) Token: 0x06001060 RID: 4192 RVA: 0x0005E264 File Offset: 0x0005C464
	// (set) Token: 0x06001061 RID: 4193 RVA: 0x0005E26C File Offset: 0x0005C46C
	public int DayIndex { get; private set; }

	// Token: 0x170004B0 RID: 1200
	// (get) Token: 0x06001062 RID: 4194 RVA: 0x0005E275 File Offset: 0x0005C475
	// (set) Token: 0x06001063 RID: 4195 RVA: 0x0005E27D File Offset: 0x0005C47D
	public uint Seed { get; private set; }

	// Token: 0x170004B1 RID: 1201
	// (get) Token: 0x06001064 RID: 4196 RVA: 0x0005E286 File Offset: 0x0005C486
	public int Expiry
	{
		get
		{
			return this.expiry;
		}
	}

	// Token: 0x170004B2 RID: 1202
	// (get) Token: 0x06001065 RID: 4197 RVA: 0x0005E28E File Offset: 0x0005C48E
	// (set) Token: 0x06001066 RID: 4198 RVA: 0x0005E296 File Offset: 0x0005C496
	public bool IsChallengeLoaded { get; private set; }

	// Token: 0x170004B3 RID: 1203
	// (get) Token: 0x06001067 RID: 4199 RVA: 0x0005E29F File Offset: 0x0005C49F
	public CityDefinition City
	{
		get
		{
			return CityDatabase.Instance[this.CityId];
		}
	}

	// Token: 0x170004B4 RID: 1204
	// (get) Token: 0x06001068 RID: 4200 RVA: 0x0005E2B1 File Offset: 0x0005C4B1
	// (set) Token: 0x06001069 RID: 4201 RVA: 0x0005E2B9 File Offset: 0x0005C4B9
	public string CityId { get; private set; }

	// Token: 0x170004B5 RID: 1205
	// (get) Token: 0x0600106A RID: 4202 RVA: 0x0005E2C4 File Offset: 0x0005C4C4
	public LocalizedString CityName
	{
		get
		{
			string currentLocaleId = LocaleDatabase.Instance.CurrentLocaleId;
			if (this.localizedCityNames.ContainsKey(currentLocaleId))
			{
				return new LocalizedString(LocaleDatabase.Instance.CurrentLocale, this.localizedCityNames[currentLocaleId]);
			}
			Locale fallbackLocale = LocaleDatabase.Instance.FallbackLocale;
			string id = fallbackLocale.Id;
			if (this.localizedCityNames.ContainsKey(id))
			{
				return new LocalizedString(fallbackLocale, this.localizedCityNames[id]);
			}
			return new LocalizedString(fallbackLocale, "");
		}
	}

	// Token: 0x170004B6 RID: 1206
	// (get) Token: 0x0600106B RID: 4203 RVA: 0x0005E344 File Offset: 0x0005C544
	// (set) Token: 0x0600106C RID: 4204 RVA: 0x0005E34C File Offset: 0x0005C54C
	public GameMode Mode { get; private set; }

	// Token: 0x0600106D RID: 4205 RVA: 0x0005E358 File Offset: 0x0005C558
	public void LoadChallenge()
	{
		if (Main.Instance.RemoteApi.IsEnabled)
		{
			if (!Main.Instance.RemoteApi.IsHandshakeComplete)
			{
				this.isWaitingToLoadChallenge = true;
				return;
			}
			this.isWaitingToLoadChallenge = false;
			if (Main.IsDemo)
			{
				return;
			}
			if (Main.Instance.RemoteApi.Url == null)
			{
				this.State = DailyChallengeState.Unavailable;
				return;
			}
			global::Metro.Debug.Log("DailyChallenge: LoadChallenge(), isGettingChallenge = {0}.", new object[] { this.isGettingChallenge });
			if (!this.isGettingChallenge)
			{
				this.isGettingChallenge = true;
				this.expiry = -1;
				this.refreshTimeout = -1f;
				Main.Instance.StartCoroutine(this.GetCurrentChallenge());
				return;
			}
		}
		else
		{
			JSON.Dictionary dictionary = DailyChallenge.GenerateLocalChallenge(DateTime.UtcNow);
			this.ProcessChallengeJson(dictionary, 0U);
		}
	}

	// Token: 0x0600106E RID: 4206 RVA: 0x0005E420 File Offset: 0x0005C620
	public void CheckCityDistribution()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		int num = 0;
		for (int i = 0; i < 10000; i++)
		{
			string @string = DailyChallenge.GenerateLocalChallenge(DateTime.UtcNow + TimeSpan.FromDays((double)i)).GetDictionary("city").GetString("id");
			int num2;
			if (dictionary.TryGetValue(@string, out num2))
			{
				dictionary[@string] = num2 + 1;
				num = Mathf.Max(num, num2 + 1);
			}
			else
			{
				dictionary[@string] = 1;
				num = Mathf.Max(num, 1);
			}
		}
		global::Metro.Debug.Log("Daily challenge city frequencies:");
		foreach (string text in dictionary.Keys)
		{
			global::Metro.Debug.Log(string.Format("{0}: {1} ({2:0.}%)", text, dictionary[text], (float)dictionary[text] * 100f / (float)num));
		}
		global::Metro.Debug.Log(string.Format("{0} cities represented of {1} in total", dictionary.Count, DailyChallenge.LocalChallengeCityIds.Count));
	}

	// Token: 0x0600106F RID: 4207 RVA: 0x0005E54C File Offset: 0x0005C74C
	public static void CheckLocalChallengeGeneration(uint dayCheckCount)
	{
		StreamWriter streamWriter = new StreamWriter(Application.persistentDataPath + "/LocalChallengeGenerationLog.txt", true);
		streamWriter.WriteLine(string.Format("Generated daily challenges ({0}): ", dayCheckCount));
		for (uint num = 0U; num < dayCheckCount; num += 1U)
		{
			DateTime dateTime = DateTime.UtcNow + TimeSpan.FromDays(num);
			JSON.Dictionary dictionary = DailyChallenge.GenerateLocalChallenge(dateTime);
			dictionary.GetInt("day", 0);
			string @string = dictionary.GetDictionary("city").GetString("id");
			GameMode @int = (GameMode)dictionary.GetInt("mode", 0);
			string text = dateTime.ToString("dd/MM/yyyy");
			streamWriter.WriteLine(string.Format("Date: {0}, City: {1}, Mode: {2}", text, @string, @int));
		}
		streamWriter.WriteLine("");
		streamWriter.Close();
	}

	// Token: 0x170004B7 RID: 1207
	// (get) Token: 0x06001070 RID: 4208 RVA: 0x0005E613 File Offset: 0x0005C813
	public int SecondsLeft
	{
		get
		{
			if (this.expiry == -1)
			{
				return -1;
			}
			if (Main.IsRetailDemo)
			{
				return 61200;
			}
			return this.expiry - Main.CurrentTimestamp;
		}
	}

	// Token: 0x06001071 RID: 4209 RVA: 0x0005E639 File Offset: 0x0005C839
	private IEnumerator GetCurrentChallenge()
	{
		uint oldSeed = this.Seed;
		this.IsChallengeLoaded = false;
		this.DayIndex = -1;
		this.Seed = 0U;
		this.expiry = -1;
		this.State = DailyChallengeState.PollingWebsite;
		if (Main.IsRetailDemo)
		{
			string text = "{\"day\":3,\"seed\":849145995,\"expiry\":1499990400,\"leaderboard\":[\"monday_1\",\"tuesday_1\",\"wednesday_1\",\"thursday_1\",\"friday_1\",\"saturday_1\",\"sunday_1\"],\"challengeIds\":[\"daily_2017-07-10\",\"daily_2017-07-11\",\"daily_2017-07-12\",\"daily_2017-07-13\",\"daily_2017-07-14\",\"daily_2017-07-15\",\"daily_2017-07-16\"],\"sunday\":{\"day\":4,\"leaderboard\":[\"sunday_0\",\"monday_1\",\"tuesday_1\",\"wednesday_1\",\"thursday_1\",\"friday_1\",\"saturday_1\"],\"challengeIds\":[\"daily_2017-07-09\",\"daily_2017-07-10\",\"daily_2017-07-11\",\"daily_2017-07-12\",\"daily_2017-07-13\",\"daily_2017-07-14\",\"daily_2017-07-15\"]},\"city\":{\"id\":\"stpetersburg\",\"name\":{\"el\":\"Αγία Πετρούπολη\",\"eo\":\"Sankt-Peterburgo\",\"ca\":\"Sant Petersburg\",\"it\":\"San Pietroburgo\",\"zh_HK\":\"聖彼得堡\",\"en_US\":\"Saint Petersburg\",\"ga\":\"Cathair Pheadair\",\"cs\":\"Petrohrad\",\"es\":\"San Petersburgo\",\"ru\":\"Санкт-Петербург\",\"nl\":\"Sint-Petersburg\",\"nn\":\"Sankt Petersburg\",\"no\":\"Sankt Petersburg\",\"th\":\"เซนต\u0e4cป\u0e35เตอร\u0e4cสเบ\u0e34ร\u0e4cก\",\"tg\":\"Санкт-Петербург\",\"zh_TW\":\"聖彼得堡\",\"pt_PT\":\"São Petersburgo\",\"pl\":\"Petersburg\",\"fr\":\"Saint-Pétersbourg\",\"bg\":\"Санкт Петербург\",\"pt_BR\":\"São Petersburgo\",\"hr\":\"Sankt-Peterburg\",\"de\":\"Sankt Petersburg\",\"sr@latin\":\"Sankt Peterburg\",\"da\":\"Sankt Petersborg\",\"fi\":\"Pietari\",\"hu\":\"Szentpétervár\",\"sv_FI\":\"S:t Petersburg\",\"ja\":\"サンクトペテルブルク\",\"zh_CN\":\"圣彼德堡\",\"sr\":\"Санкт Петербург\",\"ko\":\"상트 페테르부르크\",\"sv\":\"Sankt Petersburg\",\"sk\":\"Petrohrad\"}},\"mode\":0}";
			this.ProcessChallengeString(text, oldSeed);
			this.isGettingChallenge = false;
			yield break;
		}
		string text2 = string.Format("{0}/1/minimetro/challenge/{1}/", Main.Instance.RemoteApi.Url, Main.Instance.PlatformGroup);
		UnityWebRequest www = UnityWebRequest.Get(text2);
		global::Metro.Debug.Log("DailyChallenge: Querying daily challenge from {0}.", new object[] { text2 });
		yield return www.SendWebRequest();
		if (www.error == null && www.downloadHandler.text != null)
		{
			this.ProcessChallengeString(www.downloadHandler.text, oldSeed);
		}
		else
		{
			global::Metro.Debug.Log("DailyChallenge: Error when fetching daily challenge. Error: {0}", new object[] { www.error });
			this.State = DailyChallengeState.Unavailable;
		}
		this.isGettingChallenge = false;
		yield break;
	}

	// Token: 0x06001072 RID: 4210 RVA: 0x0005E648 File Offset: 0x0005C848
	public void SubmitScore(int score, int dayCount, Leaderboard leaderboard, bool forceSubmitScore = false)
	{
		if (this.HasBeenPlayedLocally && !forceSubmitScore)
		{
			return;
		}
		bool flag = Platform.Instance.LeaderboardState != PlatformLeaderboardState.NotSupported && leaderboard != null;
		bool flag2 = Platform.Instance.LeaderboardState != PlatformLeaderboardState.NotLoggedIn && Platform.Instance.LeaderboardState != PlatformLeaderboardState.CannotLogIn;
		if (flag && flag2)
		{
			leaderboard.UploadScore(score, dayCount, Leaderboard.ScoreType.DailyChallenge, false);
		}
		if (leaderboard != null)
		{
			Profile.Instance.AddDailyChallengeResult(leaderboard.DailyChallengeId, score, dayCount);
		}
		this.State = DailyChallengeState.AlreadyPlayed;
		if (score > 0)
		{
			Profile.Instance.CompleteAchievement("dailychallengeoneday", true, false);
			this.CheckAchievements();
		}
		Profile.Instance.Save();
	}

	// Token: 0x06001073 RID: 4211 RVA: 0x0005E6E8 File Offset: 0x0005C8E8
	public void CheckAchievements()
	{
		global::Metro.Debug.Log("DailyChallenge: CheckAchievements.");
		bool flag = true;
		int num = 0;
		int num2 = 5;
		if (LocaleDatabase.Instance.CurrentLocale.StartOfWeek == StartOfWeek.SUNDAY)
		{
			num = 1;
			num2 = 6;
		}
		for (int i = num; i < num2; i++)
		{
			LeaderboardEntry localEntry = this.leaderboards[i].GetLocalEntry();
			if (localEntry == null || localEntry.Score < 0)
			{
				flag = false;
				global::Metro.Debug.Log("DailyChallenge: No score on {0} (day {1}).", new object[]
				{
					this.leaderboards[i].Id,
					i
				});
				break;
			}
		}
		if (flag)
		{
			global::Metro.Debug.Log("DailyChallenge: Awarding oneweek achievement.");
			Profile.Instance.CompleteAchievement("dailychallengeoneweek", true, false);
		}
	}

	// Token: 0x170004B8 RID: 1208
	// (get) Token: 0x06001074 RID: 4212 RVA: 0x0005E790 File Offset: 0x0005C990
	public string TodaysLeaderboardId
	{
		get
		{
			return "daily_" + DateTime.UtcNow.ToString("yyyy-MM-dd");
		}
	}

	// Token: 0x06001075 RID: 4213 RVA: 0x0005E7B9 File Offset: 0x0005C9B9
	public Leaderboard GetLeaderboard(int dayIndex)
	{
		return this.leaderboards[dayIndex];
	}

	// Token: 0x170004B9 RID: 1209
	// (get) Token: 0x06001076 RID: 4214 RVA: 0x0005E7C3 File Offset: 0x0005C9C3
	public Leaderboard CurrentLeaderboard
	{
		get
		{
			return this.leaderboards[this.DayIndex];
		}
	}

	// Token: 0x06001077 RID: 4215 RVA: 0x0005E7D4 File Offset: 0x0005C9D4
	public void Update(float elapsedTime)
	{
		if (this.refreshTimeout > 0f)
		{
			this.refreshTimeout -= elapsedTime;
			return;
		}
		if (this.expiry != -1 && this.SecondsLeft < 0)
		{
			global::Metro.Debug.Log("DailyChallenge: Loading challenge from Update().");
			this.LoadChallenge();
		}
		if (this.isWaitingToLoadChallenge)
		{
			this.LoadChallenge();
		}
	}

	// Token: 0x06001078 RID: 4216 RVA: 0x0005E82D File Offset: 0x0005CA2D
	public void HandleLocaleChanged(Locale newLocale)
	{
		if (this.startOfWeek != newLocale.StartOfWeek)
		{
			this.startOfWeek = newLocale.StartOfWeek;
			this.Seed = 0U;
			this.LoadChallenge();
			global::Metro.Debug.Log("DailyChallenge: Loading challenge from HandleLocaleChanged().");
		}
	}

	// Token: 0x170004BA RID: 1210
	// (get) Token: 0x06001079 RID: 4217 RVA: 0x0005E860 File Offset: 0x0005CA60
	public bool HasBeenPlayedLocally
	{
		get
		{
			return this.State != DailyChallengeState.NotYetPlayed && Profile.Instance.GetDailyChallengeResult(this.TodaysLeaderboardId) != null;
		}
	}

	// Token: 0x170004BB RID: 1211
	// (get) Token: 0x0600107A RID: 4218 RVA: 0x0005E880 File Offset: 0x0005CA80
	public bool CanPlay
	{
		get
		{
			return this.State != DailyChallengeState.PollingWebsite && this.State != DailyChallengeState.Unavailable && this.State != DailyChallengeState.UnknownCity;
		}
	}

	// Token: 0x0600107B RID: 4219 RVA: 0x0005E8A4 File Offset: 0x0005CAA4
	private void PollLeaderboard()
	{
		global::Metro.Debug.Log("DailyChallenge: PollLeaderboard()");
		this.State = DailyChallengeState.PollingLeaderboard;
		this.activeLeaderboard = this.leaderboards[this.DayIndex];
		this.activeLeaderboard.SignalChange += this.OnCurrentLeaderboardChange;
		if (!this.leaderboards[this.DayIndex].DownloadScores(false))
		{
			this.State = ((Platform.Instance.LeaderboardState == PlatformLeaderboardState.NotAvailable) ? DailyChallengeState.Unavailable : DailyChallengeState.WaitingOnPlatform);
		}
	}

	// Token: 0x0600107C RID: 4220 RVA: 0x0005E918 File Offset: 0x0005CB18
	private void OnLeaderboardChange(Leaderboard leaderboard)
	{
		if (leaderboard.State == LeaderboardState.Ready)
		{
			DailyChallengeResult dailyChallengeResult = Profile.Instance.GetDailyChallengeResult(leaderboard.DailyChallengeId);
			LeaderboardEntry localEntry = leaderboard.GetLocalEntry();
			if (dailyChallengeResult != null && localEntry == null)
			{
				this.SubmitScore(dailyChallengeResult.Score, dailyChallengeResult.DayCount, leaderboard, true);
			}
			else if (localEntry != null && (dailyChallengeResult == null || dailyChallengeResult.Score != localEntry.Score))
			{
				Profile.Instance.AddDailyChallengeResult(leaderboard.DailyChallengeId, localEntry.Score, 0);
				Profile.Instance.Save();
			}
			this.CheckAchievements();
		}
	}

	// Token: 0x0600107D RID: 4221 RVA: 0x0005E9A0 File Offset: 0x0005CBA0
	private void OnCurrentLeaderboardChange(Leaderboard leaderboard)
	{
		if (leaderboard.State == LeaderboardState.Ready)
		{
			string dailyChallengeId = leaderboard.DailyChallengeId;
			if (leaderboard.HasLocalScore())
			{
				if (Profile.Instance.GetDailyChallengeResult(dailyChallengeId) != null && Profile.Instance.GetDailyChallengeResult(dailyChallengeId).Score != leaderboard.GetLocalEntry().Score)
				{
					Profile.Instance.AddDailyChallengeResult(leaderboard.DailyChallengeId, leaderboard.GetLocalEntry().Score, 0);
					Profile.Instance.Save();
				}
				this.State = DailyChallengeState.AlreadyPlayed;
				return;
			}
			if (Profile.Instance.GetDailyChallengeResult(dailyChallengeId) != null && dailyChallengeId == leaderboard.DailyChallengeId)
			{
				DailyChallengeResult dailyChallengeResult = Profile.Instance.GetDailyChallengeResult(dailyChallengeId);
				this.SubmitScore(dailyChallengeResult.Score, dailyChallengeResult.DayCount, leaderboard, true);
				this.State = DailyChallengeState.AlreadyPlayed;
				return;
			}
			this.State = DailyChallengeState.NotYetPlayed;
			return;
		}
		else
		{
			if (leaderboard.State == LeaderboardState.Loading)
			{
				this.State = DailyChallengeState.PollingLeaderboard;
				return;
			}
			if (!Main.Instance.RemoteApi.IsEnabled)
			{
				this.State = (this.HasBeenPlayedLocally ? DailyChallengeState.AlreadyPlayed : DailyChallengeState.NotYetPlayed);
				return;
			}
			if (leaderboard.State == LeaderboardState.Waiting)
			{
				this.State = ((Platform.Instance.LeaderboardState == PlatformLeaderboardState.NotAvailable) ? DailyChallengeState.Unavailable : DailyChallengeState.WaitingOnPlatform);
				return;
			}
			this.State = DailyChallengeState.Unavailable;
			return;
		}
	}

	// Token: 0x0600107E RID: 4222 RVA: 0x0005EACC File Offset: 0x0005CCCC
	private void ProcessChallengeString(string challengeJson, uint oldSeed)
	{
		JSON.Dictionary dictionary = JSON.LoadFromString(challengeJson) as JSON.Dictionary;
		if (!this.ProcessChallengeJson(dictionary, oldSeed))
		{
			global::Metro.Debug.Log("DailyChallenge: Unable to validate JSON.\n{0}", new object[] { challengeJson });
		}
	}

	// Token: 0x0600107F RID: 4223 RVA: 0x0005EB04 File Offset: 0x0005CD04
	private bool ProcessChallengeJson(JSON.Dictionary jsonObject, uint oldSeed)
	{
		if (!this.ValidateJSON(jsonObject))
		{
			this.State = DailyChallengeState.Unavailable;
			return false;
		}
		string text = LocaleDatabase.Instance.CurrentLocale.StartOfWeek.ToString().ToLower();
		JSON.Dictionary dictionary = jsonObject.GetDictionary(text);
		if (dictionary == null)
		{
			dictionary = jsonObject;
		}
		this.DayIndex = dictionary.GetInt("day", 0);
		this.Seed = (uint)jsonObject.GetInt("seed", 0);
		this.Mode = (GameMode)jsonObject.GetInt("mode", 0);
		this.expiry = jsonObject.GetInt("expiry", 0);
		this.IsChallengeLoaded = true;
		global::Metro.Debug.Log("DailyChallenge: DayIndex: {0}. Expiry: {1} (current timestamp: {2}, {3} seconds remaining).", new object[]
		{
			this.DayIndex,
			this.expiry,
			Main.CurrentTimestamp,
			this.expiry - Main.CurrentTimestamp
		});
		if (oldSeed == this.Seed)
		{
			global::Metro.Debug.Log("DailyChallenge: Detected repeat seed, preventing rapid challenge refresh.");
			this.refreshTimeout = 1800f;
		}
		JSON.Dictionary dictionary2 = jsonObject.GetDictionary("city");
		this.CityId = dictionary2.GetString("id");
		global::Metro.Debug.Log("DailyChallenge: Loading city {0} on seed {1}.", new object[] { this.CityId, this.Seed });
		JSON.Dictionary dictionary3 = dictionary2.GetDictionary("name");
		this.localizedCityNames.Clear();
		foreach (string text2 in dictionary3.Keys)
		{
			this.localizedCityNames[text2] = dictionary3.GetString(text2);
		}
		if (this.activeLeaderboard != null)
		{
			this.activeLeaderboard.SignalChange -= this.OnCurrentLeaderboardChange;
			this.activeLeaderboard = null;
		}
		JSON.Array array = dictionary.GetArray("leaderboard");
		JSON.Array array2 = dictionary.GetArray("challengeIds");
		for (int i = 0; i < 7; i++)
		{
			if (this.leaderboards[i] != null)
			{
				this.leaderboards[i].SignalChange -= this.OnLeaderboardChange;
			}
			this.leaderboards[i] = new Leaderboard(array.GetString(i), array2.GetString(i));
			this.leaderboards[i].SignalChange += this.OnLeaderboardChange;
		}
		if (this.City == null)
		{
			this.State = DailyChallengeState.UnknownCity;
		}
		else if (Platform.Instance.LeaderboardState != PlatformLeaderboardState.NotSupported)
		{
			this.PollLeaderboard();
		}
		else if (Profile.Instance.GetDailyChallengeResult(this.TodaysLeaderboardId) != null)
		{
			this.State = DailyChallengeState.AlreadyPlayed;
		}
		else
		{
			this.State = DailyChallengeState.NotYetPlayed;
		}
		return true;
	}

	// Token: 0x06001080 RID: 4224 RVA: 0x0005EDB8 File Offset: 0x0005CFB8
	private bool ValidateJSON(JSON.Dictionary jsonObject)
	{
		if (jsonObject == null || !jsonObject.ContainsKey("day") || !jsonObject.ContainsKey("seed") || !jsonObject.ContainsKey("city") || !jsonObject.ContainsKey("mode") || !jsonObject.ContainsKey("expiry") || !jsonObject.ContainsKey("leaderboard"))
		{
			return false;
		}
		JSON.Dictionary dictionary = jsonObject.GetDictionary("city");
		if (dictionary == null)
		{
			return false;
		}
		if (!dictionary.ContainsKey("id") || dictionary.GetDictionary("name") == null)
		{
			return false;
		}
		JSON.Array array = jsonObject.GetArray("leaderboard");
		if (array == null || array.Count != 7)
		{
			return false;
		}
		for (int i = 0; i < 7; i++)
		{
			if (array.GetString(i) == null)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001081 RID: 4225 RVA: 0x0005EE78 File Offset: 0x0005D078
	private static JSON.Dictionary GenerateLocalChallenge(DateTime timestamp)
	{
		if (DailyChallenge.LocalChallengeCityIds == null)
		{
			DailyChallenge.LocalChallengeCityIds = new List<string>();
			DailyChallenge.LocalChallengeCityIds.Add("london");
			DailyChallenge.LocalChallengeCityIds.Add("auckland");
			DailyChallenge.LocalChallengeCityIds.Add("barcelona");
			DailyChallenge.LocalChallengeCityIds.Add("berlin");
			DailyChallenge.LocalChallengeCityIds.Add("cairo");
			DailyChallenge.LocalChallengeCityIds.Add("chicago");
			DailyChallenge.LocalChallengeCityIds.Add("chongqing");
			DailyChallenge.LocalChallengeCityIds.Add("guangzhou");
			DailyChallenge.LocalChallengeCityIds.Add("hongkong");
			DailyChallenge.LocalChallengeCityIds.Add("istanbul");
			DailyChallenge.LocalChallengeCityIds.Add("lagos");
			DailyChallenge.LocalChallengeCityIds.Add("melbourne");
			DailyChallenge.LocalChallengeCityIds.Add("montreal");
			DailyChallenge.LocalChallengeCityIds.Add("mumbai");
			DailyChallenge.LocalChallengeCityIds.Add("nyc");
			DailyChallenge.LocalChallengeCityIds.Add("nyc1972");
			DailyChallenge.LocalChallengeCityIds.Add("osaka");
			DailyChallenge.LocalChallengeCityIds.Add("paris");
			DailyChallenge.LocalChallengeCityIds.Add("paris1937");
			DailyChallenge.LocalChallengeCityIds.Add("sanfrancisco");
			DailyChallenge.LocalChallengeCityIds.Add("santiago");
			DailyChallenge.LocalChallengeCityIds.Add("seoul");
			DailyChallenge.LocalChallengeCityIds.Add("shanghai");
			DailyChallenge.LocalChallengeCityIds.Add("singapore");
			DailyChallenge.LocalChallengeCityIds.Add("stockholm");
			DailyChallenge.LocalChallengeCityIds.Add("saopaulo");
			DailyChallenge.LocalChallengeCityIds.Add("washingtondc");
			DailyChallenge.LocalChallengeCityIds.Add("london1960");
			DailyChallenge.LocalChallengeCityIds.Add("warsaw");
			DailyChallenge.LocalChallengeCityIds.Add("lisbon");
			DailyChallenge.LocalChallengeCityIds.Add("tokyo");
			DailyChallenge.LocalChallengeCityIds.Add("budapest");
			DailyChallenge.LocalChallengeCityIds.Add("tashkent");
			DailyChallenge.LocalChallengeCityIds.Add("nanjing");
			DailyChallenge.LocalChallengeCityIds.Add("addisababa");
		}
		int num = timestamp.DayOfWeek - DayOfWeek.Monday;
		if (num == -1)
		{
			num = 6;
		}
		if (num < 0 || num >= 7)
		{
			num = (num + 7) % 7;
		}
		int year = timestamp.Year;
		int num2 = timestamp.DayOfYear - 1;
		Randomator randomator = new Randomator((uint)(year * num2));
		int num3 = randomator.Generate();
		DateTime dateTime = timestamp.Date.AddDays(1.0);
		List<object> list = new List<object>();
		List<object> list2 = new List<object>();
		for (int i = 0; i < 7; i++)
		{
			DateTime dateTime2 = timestamp.Date.AddDays((double)(-(double)num + i));
			string text = string.Format("daily_{0}-{1:D2}-{2:D2}", dateTime2.Year, dateTime2.Month, dateTime2.Day);
			list.Add(text);
			list2.Add(text);
		}
		int num4 = (num + 1) % 7;
		List<object> list3 = new List<object>();
		List<object> list4 = new List<object>();
		for (int j = 0; j < 7; j++)
		{
			DateTime dateTime3 = timestamp.Date.AddDays((double)(-(double)num4 + j));
			string text2 = string.Format("daily_{0}-{1:D2}-{2:D2}", dateTime3.Year, dateTime3.Month, dateTime3.Day);
			list3.Add(text2);
			list4.Add(text2);
		}
		int num5 = randomator.Generate() % DailyChallenge.LocalChallengeCityIds.Count;
		string text3 = DailyChallenge.LocalChallengeCityIds[num5];
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		CityDefinition cityDefinition = CityDatabase.Instance[text3];
		if (cityDefinition != null)
		{
			StringId nameId = cityDefinition.NameId;
			LocaleDatabase localeDatabase = LocaleDatabase.Instance;
			int localeCount = localeDatabase.LocaleCount;
			for (int k = 0; k < localeCount; k++)
			{
				Locale locale = localeDatabase.GetLocale(k);
				if (locale != null && locale.IsSelectable)
				{
					dictionary.Add(locale.Id, locale.GetString(nameId).localString);
				}
			}
		}
		int num6 = (((year + num2) % 4 == 0) ? 2 : 0);
		if (Main.Instance.PlatformGroup == "mobile")
		{
			int num7 = (Main.ConvertDateTimeToSecondsSinceUnixEpoch(timestamp) / 86400 - 3) / 7 % 2;
			list[0] = string.Format("monday_{0}", num7);
			list[1] = string.Format("tuesday_{0}", num7);
			list[2] = string.Format("wednesday_{0}", num7);
			list[3] = string.Format("thursday_{0}", num7);
			list[4] = string.Format("friday_{0}", num7);
			list[5] = string.Format("saturday_{0}", num7);
			list[6] = string.Format("sunday_{0}", num7);
			int num8 = ((num == 6) ? num7 : (1 - num7));
			int num9 = 1 - num8;
			list3[0] = string.Format("sunday_{0}", num8);
			list3[1] = string.Format("monday_{0}", num9);
			list3[2] = string.Format("tuesday_{0}", num9);
			list3[3] = string.Format("wednesday_{0}", num9);
			list3[4] = string.Format("thursday_{0}", num9);
			list3[5] = string.Format("friday_{0}", num9);
			list3[6] = string.Format("saturday_{0}", num9);
		}
		Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
		dictionary2["day"] = (long)num;
		dictionary2["seed"] = (long)num3;
		dictionary2["expiry"] = (long)Main.ConvertDateTimeToSecondsSinceUnixEpoch(dateTime);
		dictionary2["leaderboard"] = list;
		dictionary2["challengeIds"] = list2;
		dictionary2["sunday"] = new Dictionary<string, object>
		{
			{
				"day",
				(long)num4
			},
			{ "leaderboard", list3 },
			{ "challengeIds", list4 }
		};
		dictionary2["city"] = new Dictionary<string, object>
		{
			{ "id", text3 },
			{ "name", dictionary }
		};
		dictionary2["mode"] = (long)num6;
		return new JSON.Dictionary(dictionary2);
	}

	// Token: 0x04000967 RID: 2407
	private static DailyChallenge instance;

	// Token: 0x04000969 RID: 2409
	private DailyChallengeState state;

	// Token: 0x0400096C RID: 2412
	private int expiry = -1;

	// Token: 0x0400096D RID: 2413
	private float refreshTimeout = -1f;

	// Token: 0x0400096F RID: 2415
	public const int LeaderboardCount = 7;

	// Token: 0x04000970 RID: 2416
	private Leaderboard[] leaderboards = new Leaderboard[7];

	// Token: 0x04000971 RID: 2417
	private Leaderboard activeLeaderboard;

	// Token: 0x04000972 RID: 2418
	private static List<string> LocalChallengeCityIds;

	// Token: 0x04000975 RID: 2421
	private Dictionary<string, string> localizedCityNames = new Dictionary<string, string>();

	// Token: 0x04000976 RID: 2422
	private StartOfWeek startOfWeek;

	// Token: 0x04000977 RID: 2423
	private bool isWaitingToLoadChallenge;

	// Token: 0x04000978 RID: 2424
	private bool isGettingChallenge;

	// Token: 0x02000169 RID: 361
	// (Invoke) Token: 0x06001083 RID: 4227
	public delegate void SignalDelegate(DailyChallenge challenge);
}
