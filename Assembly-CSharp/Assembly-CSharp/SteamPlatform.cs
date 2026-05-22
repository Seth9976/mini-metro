using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using AOT;
using Metro;
using Steamworks;
using UI;
using UnityEngine;

// Token: 0x020002EF RID: 751
public class SteamPlatform : Platform
{
	// Token: 0x06001FA9 RID: 8105
	[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
	public static extern IntPtr GetModuleHandle(string lpModuleName);

	// Token: 0x06001FAA RID: 8106
	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern uint GetModuleFileName([In] IntPtr hModule, [Out] StringBuilder lpFilename, [MarshalAs(UnmanagedType.U4)] [In] int nSize);

	// Token: 0x06001FAB RID: 8107 RVA: 0x000CF328 File Offset: 0x000CD528
	private string GetDllPath(string dll)
	{
		StringBuilder stringBuilder = new StringBuilder(260);
		IntPtr moduleHandle = SteamPlatform.GetModuleHandle(dll);
		if (moduleHandle == IntPtr.Zero)
		{
			return null;
		}
		if (SteamPlatform.GetModuleFileName(moduleHandle, stringBuilder, stringBuilder.Capacity) <= 0U)
		{
			return null;
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06001FAC RID: 8108 RVA: 0x000CF370 File Offset: 0x000CD570
	private static bool CheckSteamDll()
	{
		string text;
		int num;
		if (IntPtr.Size == 4)
		{
			text = "steam_api.dll";
			num = 239392;
		}
		else
		{
			text = "steam_api64.dll";
			num = 264480;
		}
		IntPtr moduleHandle = SteamPlatform.GetModuleHandle(text);
		if (moduleHandle == IntPtr.Zero)
		{
			return true;
		}
		StringBuilder stringBuilder = new StringBuilder(256);
		SteamPlatform.GetModuleFileName(moduleHandle, stringBuilder, stringBuilder.Capacity);
		string text2 = stringBuilder.ToString();
		if (File.Exists(text2))
		{
			FileInfo fileInfo = new FileInfo(text2);
			if (fileInfo.Length != (long)num)
			{
				global::Metro.Debug.Log("SteamPlatform: Expected {0} to be {1} bytes, but it was {2}.", new object[] { text2, num, fileInfo.Length });
				return false;
			}
			string fileVersion = FileVersionInfo.GetVersionInfo(text2).FileVersion;
			if (fileVersion != "06.06.99.59")
			{
				global::Metro.Debug.Log("SteamPlatform: Expected {0} to be version {1}, but it was {2}.", new object[] { text2, "06.06.99.59", fileVersion });
				return false;
			}
		}
		else
		{
			global::Metro.Debug.Log("SteamPlatform: Couldn't find {0}.", new object[] { text2 });
		}
		return true;
	}

	// Token: 0x06001FAD RID: 8109 RVA: 0x000CF47C File Offset: 0x000CD67C
	public override bool Start()
	{
		global::Metro.Debug.Log("SteamPlatform: Start().");
		base.Id = "steam";
		base.HistogramPlatformId = "steam";
		base.LeaderboardState = PlatformLeaderboardState.WaitingOnInitialization;
		try
		{
			SteamPlatform.CheckSteamDll();
			global::Metro.Debug.Log("SteamPlatform: Steamworks.SteamAPI.Init().");
			this.started = SteamAPI.Init();
			global::Metro.Debug.Log("SteamPlatform: this.started = {0}.", new object[] { this.started });
			base.StatusMessage = (this.started ? "initialised" : "failed to initialise");
		}
		catch (Exception ex)
		{
			global::Metro.Debug.Log("SteamPlatform: Caught exception.");
			global::Metro.Debug.Log(ex.ToString());
			base.StatusMessage = "disabled due to exception";
			global::Metro.Debug.Log("SteamPlatform: Dumping environment variables.");
			IDictionary environmentVariables = Environment.GetEnvironmentVariables();
			if (environmentVariables != null)
			{
				foreach (object obj in environmentVariables)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					global::Metro.Debug.Log("{0} = {1}", new object[] { dictionaryEntry.Key, dictionaryEntry.Value });
				}
			}
			this.started = false;
		}
		string dllPath = this.GetDllPath("steam_api.dll");
		global::Metro.Debug.Log("Steam DLL: {0}", new object[] { dllPath });
		if (!this.started)
		{
			global::Metro.Debug.Log("Steam: Failed to initialise.");
			base.LeaderboardState = PlatformLeaderboardState.CannotLogIn;
			return false;
		}
		global::Metro.Debug.Log("Steam: Initialised.");
		SteamUtils.SetOverlayNotificationPosition(ENotificationPosition.k_EPositionBottomLeft);
		this.warningMessageHook = new SteamAPIWarningMessageHook_t(SteamPlatform.DebugTextHook);
		SteamClient.SetWarningMessageHook(this.warningMessageHook);
		this.InitSteamUgc();
		this.leaderboardFindResultCallback = new CallResult<LeaderboardFindResult_t>(new CallResult<LeaderboardFindResult_t>.APIDispatchDelegate(this.OnLeaderboardFindResult));
		this.leaderboardScoreUploadedCallback = new CallResult<LeaderboardScoreUploaded_t>(new CallResult<LeaderboardScoreUploaded_t>.APIDispatchDelegate(this.OnLeaderboardScoreUploaded));
		this.leaderboardScoresDownloadedCallback = new CallResult<LeaderboardScoresDownloaded_t>(new CallResult<LeaderboardScoresDownloaded_t>.APIDispatchDelegate(this.OnLeaderboardScoresDownloaded));
		this.createUgcItemCallback = new CallResult<CreateItemResult_t>(new CallResult<CreateItemResult_t>.APIDispatchDelegate(this.OnCreateUgcItem));
		this.submitUgcItemCallback = new CallResult<SubmitItemUpdateResult_t>(new CallResult<SubmitItemUpdateResult_t>.APIDispatchDelegate(this.OnSubmitUgcItem));
		int fileCount = SteamRemoteStorage.GetFileCount();
		for (int i = 0; i < fileCount; i++)
		{
			int num = 0;
			string fileNameAndSize = SteamRemoteStorage.GetFileNameAndSize(i, out num);
			global::Metro.Debug.Log("Steam: {0} ({1} bytes) available in cloud.", new object[] { fileNameAndSize, num });
		}
		base.LeaderboardState = (SteamUser.BLoggedOn() ? PlatformLeaderboardState.Available : PlatformLeaderboardState.NotLoggedIn);
		return true;
	}

	// Token: 0x06001FAE RID: 8110 RVA: 0x000CF6F0 File Offset: 0x000CD8F0
	public override void Stop()
	{
		if (this.started)
		{
			global::Metro.Debug.Log("Steam: Shutting down.");
			SteamAPI.Shutdown();
			this.started = false;
		}
	}

	// Token: 0x06001FAF RID: 8111 RVA: 0x000CF710 File Offset: 0x000CD910
	public override void Update()
	{
		if (!this.started)
		{
			return;
		}
		if (!this.hasSyncedCloud)
		{
			if (Profile.Instance.SyncToCloud)
			{
				byte[] array = this.ReadFromCloud("profile.json");
				if (array != null)
				{
					ProfileData profileData = ProfileData.FromJSON(array);
					if (profileData != null)
					{
						Profile.Instance.MergeCloudProfile(profileData);
					}
				}
				byte[] array2 = this.ReadFromCloud("savegame.dat");
				if (array2 != null)
				{
					GameArchive gameArchive = GameArchive.FromStream(new BinaryReader(new MemoryStream(array2)));
					if (gameArchive != null)
					{
						if (gameArchive.City.Definition != null)
						{
							Profile.Instance.SetCloudGameArchive(gameArchive);
						}
						else
						{
							global::Metro.Debug.Log("Profile: Failed to load game archive, definition could not be found. You may have uninstalled the map.");
						}
					}
				}
			}
			this.hasSyncedCloud = true;
		}
		if (!this.hasSyncedProfile)
		{
			base.SyncAchievements();
			this.hasSyncedProfile = true;
		}
		if (!this.hasSyncedHighScores)
		{
			base.SyncHighScores();
			this.hasSyncedHighScores = true;
		}
		SteamAPI.RunCallbacks();
		while (this.leaderboardRequests.Count > 0)
		{
			if (this.currentRequest != null)
			{
				break;
			}
			SteamPlatform.LeaderboardRequest leaderboardRequest = this.leaderboardRequests[0];
			this.leaderboardRequests.RemoveAt(0);
			this.StartLeaderboardRequest(leaderboardRequest);
		}
		while (this.ugcRequests.Count > 0 && this.currentUgcRequest == null)
		{
			SteamPlatform.UgcRequest ugcRequest = this.ugcRequests[0];
			this.ugcRequests.RemoveAt(0);
			this.StartUgcRequest(ugcRequest);
		}
	}

	// Token: 0x170007DA RID: 2010
	// (get) Token: 0x06001FB0 RID: 8112 RVA: 0x000CF854 File Offset: 0x000CDA54
	public override string LocaleId
	{
		get
		{
			if (!this.started)
			{
				return base.LocaleId;
			}
			string text = this.DefaultLocaleId;
			global::Metro.Debug.Log("Steam: Default language is {0}.", new object[] { SteamApps.GetCurrentGameLanguage() });
			string currentGameLanguage = SteamApps.GetCurrentGameLanguage();
			uint num = <PrivateImplementationDetails>.ComputeStringHash(currentGameLanguage);
			if (num <= 1703858441U)
			{
				if (num <= 505713757U)
				{
					if (num <= 319214730U)
					{
						if (num != 308944030U)
						{
							if (num != 316123288U)
							{
								if (num == 319214730U)
								{
									if (currentGameLanguage == "romanian")
									{
										text = "ro";
									}
								}
							}
							else if (currentGameLanguage == "danish")
							{
								text = "da";
							}
						}
						else if (currentGameLanguage == "swedish")
						{
							text = "sv_SE";
						}
					}
					else if (num != 380651494U)
					{
						if (num != 497316822U)
						{
							if (num == 505713757U)
							{
								if (currentGameLanguage == "brazilian")
								{
									text = "pt_BR";
								}
							}
						}
						else if (currentGameLanguage == "bulgarian")
						{
							text = "bg";
						}
					}
					else if (currentGameLanguage == "russian")
					{
						text = "ru";
					}
				}
				else if (num <= 693158059U)
				{
					if (num != 599131013U)
					{
						if (num != 683056061U)
						{
							if (num == 693158059U)
							{
								if (currentGameLanguage == "norwegian")
								{
									text = "no";
								}
							}
						}
						else if (currentGameLanguage == "ukrainian")
						{
							text = "uk";
						}
					}
					else if (currentGameLanguage == "french")
					{
						text = "fr";
					}
				}
				else if (num != 1544226106U)
				{
					if (num != 1580935484U)
					{
						if (num == 1703858441U)
						{
							if (currentGameLanguage == "arabic")
							{
								text = "ar";
							}
						}
					}
					else if (currentGameLanguage == "portuguese")
					{
						text = "pt_PT";
					}
				}
				else if (currentGameLanguage == "hungarian")
				{
					text = "hu";
				}
			}
			else if (num <= 3229236340U)
			{
				if (num <= 2798875500U)
				{
					if (num != 1901528810U)
					{
						if (num != 2471602315U)
						{
							if (num == 2798875500U)
							{
								if (currentGameLanguage == "czech")
								{
									text = "cs";
								}
							}
						}
						else if (currentGameLanguage == "italian")
						{
							text = "it";
						}
					}
					else if (currentGameLanguage == "japanese")
					{
						text = "ja";
					}
				}
				else if (num != 2805355685U)
				{
					if (num != 3180870988U)
					{
						if (num == 3229236340U)
						{
							if (currentGameLanguage == "finnish")
							{
								text = "fi";
							}
						}
					}
					else if (currentGameLanguage == "polish")
					{
						text = "pl";
					}
				}
				else if (currentGameLanguage == "schinese")
				{
					text = "zh_CN";
				}
			}
			else if (num <= 3719199419U)
			{
				if (num != 3264533134U)
				{
					if (num != 3405445907U)
					{
						if (num == 3719199419U)
						{
							if (currentGameLanguage == "spanish")
							{
								text = "es_ES";
							}
						}
					}
					else if (currentGameLanguage == "german")
					{
						text = "de";
					}
				}
				else if (currentGameLanguage == "tchinese")
				{
					text = "zh_TW";
				}
			}
			else if (num <= 3759690811U)
			{
				if (num != 3739448251U)
				{
					if (num == 3759690811U)
					{
						if (currentGameLanguage == "thai")
						{
							text = "th";
						}
					}
				}
				else if (currentGameLanguage == "turkish")
				{
					text = "tr";
				}
			}
			else if (num != 4151292721U)
			{
				if (num == 4263372803U)
				{
					if (currentGameLanguage == "greek")
					{
						text = "el";
					}
				}
			}
			else if (currentGameLanguage == "dutch")
			{
				text = "nl";
			}
			return text;
		}
	}

	// Token: 0x06001FB1 RID: 8113 RVA: 0x000CFD08 File Offset: 0x000CDF08
	public override void AddInterfaceToOptionsScreen(Panel optionsPanel)
	{
		bool flag = this.started;
	}

	// Token: 0x06001FB2 RID: 8114 RVA: 0x000CFD14 File Offset: 0x000CDF14
	public override void AddLoginInterfaceToLeaderboard(Panel leaderboardPanel)
	{
		Label label = leaderboardPanel.AddParagraph(new StringKey(StringId.LEADERBOARD_CONNECT_REQUEST, new Dictionary<StringParameterId, string> { 
		{
			StringParameterId.SERVICE,
			LocaleDatabase.Instance.CurrentLocale.IllativeFormat("Steam")
		} }), LeaderboardPanel.MessageFont, TextJustification.Center, 12f, 4f, 1);
		label.SetAnchor(0.5f, 1f);
		label.x += leaderboardPanel.Width * 0.5f;
	}

	// Token: 0x06001FB3 RID: 8115 RVA: 0x000CFD90 File Offset: 0x000CDF90
	protected override void SetRichPresence(string location, bool isLocationTranslated, string mode = "", int score = 0)
	{
		if (!this.started)
		{
			return;
		}
		SteamFriends.SetRichPresence("status", location);
		if (string.IsNullOrEmpty(mode) || location.ToLower() == "menu")
		{
			SteamFriends.SetRichPresence("steam_display", "#AtMenu");
			return;
		}
		SteamFriends.SetRichPresence("mode", mode.ToLower());
		SteamFriends.SetRichPresence("city", isLocationTranslated ? location.ToLower() : location);
		if (score > 0)
		{
			SteamFriends.SetRichPresence("score", score.ToString());
			SteamFriends.SetRichPresence("steam_display", isLocationTranslated ? "#ModeCityScore" : "#ModeUntranslatedCityScore");
			return;
		}
		SteamFriends.SetRichPresence("steam_display", isLocationTranslated ? "#ModeCity" : "#ModeUntranslatedCity");
	}

	// Token: 0x06001FB4 RID: 8116 RVA: 0x000CFE54 File Offset: 0x000CE054
	public override bool UploadScore(Leaderboard leaderboard, int score, int dayCount, bool force = false)
	{
		if (!this.started)
		{
			global::Metro.Debug.Log("SteamPlatform::UploadScore({0}, {1}, {2}, {3}) failed, Steam not started", new object[] { leaderboard.Id, score, dayCount, force });
			return false;
		}
		if (leaderboard.PlatformId == 0UL)
		{
			this.AddLeaderboardRequest(SteamPlatform.LeaderboardRequest.FindRequest(leaderboard));
		}
		global::Metro.Debug.Log("SteamPlatform::UploadScore({0}, {1}, {2}, {3}) request queued.", new object[] { leaderboard.Id, score, dayCount, force });
		this.AddLeaderboardRequest(SteamPlatform.LeaderboardRequest.UploadScoreRequest(leaderboard, score, dayCount, force));
		return true;
	}

	// Token: 0x06001FB5 RID: 8117 RVA: 0x000CFEFA File Offset: 0x000CE0FA
	public override bool DownloadScores(Leaderboard leaderboard, bool lowPriority = false)
	{
		return this.started && this.PopulateLeaderboard(leaderboard, false, lowPriority);
	}

	// Token: 0x06001FB6 RID: 8118 RVA: 0x000CFF10 File Offset: 0x000CE110
	public override bool IsLeaderboardDownloading(Leaderboard leaderboard)
	{
		SteamPlatform.LeaderboardRequest leaderboardRequest = this.currentRequest;
		if (((leaderboardRequest != null) ? leaderboardRequest.leaderboard : null) == leaderboard)
		{
			return true;
		}
		using (List<SteamPlatform.LeaderboardRequest>.Enumerator enumerator = this.leaderboardRequests.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.leaderboard == leaderboard)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06001FB7 RID: 8119 RVA: 0x000CFF84 File Offset: 0x000CE184
	public override bool CompleteAchievement(Achievement achievement, bool showNotification)
	{
		if (!this.started)
		{
			global::Metro.Debug.Log("Steam: Not completing achievement, Steam not started.");
			return false;
		}
		try
		{
			global::Metro.Debug.Log("Steam: Completing achievement '{0}'.", new object[] { achievement.Id });
			SteamUserStats.SetAchievement(achievement.Id);
			SteamUserStats.StoreStats();
		}
		catch (Exception ex)
		{
			global::Metro.Debug.Log(ex.ToString());
			return false;
		}
		return true;
	}

	// Token: 0x06001FB8 RID: 8120 RVA: 0x000CFFF4 File Offset: 0x000CE1F4
	public override bool IsAchievementCompleted(AchievementDefinition achievement)
	{
		if (!this.started)
		{
			return false;
		}
		bool flag = false;
		try
		{
			SteamUserStats.GetAchievement(achievement.Id, out flag);
		}
		catch (Exception ex)
		{
			global::Metro.Debug.Log(ex.ToString());
			return false;
		}
		return flag;
	}

	// Token: 0x06001FB9 RID: 8121 RVA: 0x000D0040 File Offset: 0x000CE240
	private bool StartLeaderboardRequest(SteamPlatform.LeaderboardRequest request)
	{
		if (request.type == SteamPlatform.LeaderboardRequest.Type.FIND)
		{
			SteamAPICall_t steamAPICall_t = SteamUserStats.FindOrCreateLeaderboard(request.leaderboard.Id, ELeaderboardSortMethod.k_ELeaderboardSortMethodDescending, ELeaderboardDisplayType.k_ELeaderboardDisplayTypeNumeric);
			this.leaderboardFindResultCallback.Set(steamAPICall_t, null);
			this.currentRequest = request;
			return true;
		}
		if (request.type == SteamPlatform.LeaderboardRequest.Type.UPLOAD)
		{
			global::Metro.Debug.Log("SteamPlatform::StartLeaderboardRequest({0}, {1})", new object[]
			{
				request.leaderboard.PlatformId,
				request.score
			});
			ELeaderboardUploadScoreMethod eleaderboardUploadScoreMethod = (request.force ? ELeaderboardUploadScoreMethod.k_ELeaderboardUploadScoreMethodForceUpdate : ELeaderboardUploadScoreMethod.k_ELeaderboardUploadScoreMethodKeepBest);
			SteamAPICall_t steamAPICall_t2 = SteamUserStats.UploadLeaderboardScore(new SteamLeaderboard_t(request.leaderboard.PlatformId), eleaderboardUploadScoreMethod, request.score, new int[] { request.dayCount }, 1);
			this.leaderboardScoreUploadedCallback.Set(steamAPICall_t2, null);
			this.currentRequest = request;
			return true;
		}
		if (request.type == SteamPlatform.LeaderboardRequest.Type.DOWNLOAD)
		{
			this.isRequestModifyingLeaderboard = true;
			int num = 0;
			int num2 = 0;
			if (request.dataRequest == ELeaderboardDataRequest.k_ELeaderboardDataRequestGlobal)
			{
				num = 1;
				num2 = 10;
			}
			else if (request.dataRequest == ELeaderboardDataRequest.k_ELeaderboardDataRequestGlobalAroundUser)
			{
				num = -5;
				num2 = 5;
			}
			SteamAPICall_t steamAPICall_t3 = SteamUserStats.DownloadLeaderboardEntries(new SteamLeaderboard_t(request.leaderboard.PlatformId), request.dataRequest, num, num2);
			this.leaderboardScoresDownloadedCallback.Set(steamAPICall_t3, null);
			this.currentRequest = request;
			return true;
		}
		return false;
	}

	// Token: 0x06001FBA RID: 8122 RVA: 0x000D0178 File Offset: 0x000CE378
	private void EndLeaderboardRequest(bool success)
	{
		if (this.currentRequest == null)
		{
			return;
		}
		if (!success)
		{
			while (this.leaderboardRequests.Count > 0 && this.leaderboardRequests[0].leaderboard == this.currentRequest.leaderboard)
			{
				this.leaderboardRequests.RemoveAt(0);
			}
			if (this.isRequestModifyingLeaderboard)
			{
				this.currentRequest.leaderboard.OnLoad(false);
			}
		}
		else if ((this.leaderboardRequests.Count == 0 || this.leaderboardRequests[0].leaderboard != this.currentRequest.leaderboard) && this.isRequestModifyingLeaderboard)
		{
			base.SyncPlayerScore(this.currentRequest.leaderboard, false);
			this.currentRequest.leaderboard.OnLoad(true);
		}
		this.isRequestModifyingLeaderboard = false;
		this.currentRequest = null;
	}

	// Token: 0x06001FBB RID: 8123 RVA: 0x000D024C File Offset: 0x000CE44C
	private void AddLeaderboardRequest(SteamPlatform.LeaderboardRequest request)
	{
		if (request.lowPriority)
		{
			this.leaderboardRequests.Add(request);
			return;
		}
		int num = 0;
		while (num < this.leaderboardRequests.Count && !this.leaderboardRequests[num].lowPriority)
		{
			num++;
		}
		this.leaderboardRequests.Insert(num, request);
	}

	// Token: 0x06001FBC RID: 8124 RVA: 0x000D02A4 File Offset: 0x000CE4A4
	private bool PopulateLeaderboard(Leaderboard leaderboard, bool force = false, bool lowPriority = false)
	{
		if (force || leaderboard.NeedsPopulating)
		{
			leaderboard.Clear();
			if (leaderboard.PlatformId == 0UL)
			{
				this.AddLeaderboardRequest(SteamPlatform.LeaderboardRequest.FindRequest(leaderboard));
			}
			this.AddLeaderboardRequest(SteamPlatform.LeaderboardRequest.DownloadScoresRequest(leaderboard, ELeaderboardDataRequest.k_ELeaderboardDataRequestGlobal, lowPriority));
			this.AddLeaderboardRequest(SteamPlatform.LeaderboardRequest.DownloadScoresRequest(leaderboard, ELeaderboardDataRequest.k_ELeaderboardDataRequestGlobalAroundUser, lowPriority));
			this.AddLeaderboardRequest(SteamPlatform.LeaderboardRequest.DownloadScoresRequest(leaderboard, ELeaderboardDataRequest.k_ELeaderboardDataRequestFriends, lowPriority));
		}
		return true;
	}

	// Token: 0x06001FBD RID: 8125 RVA: 0x000D0304 File Offset: 0x000CE504
	[MonoPInvokeCallback(typeof(Action<LeaderboardFindResult_t, bool>))]
	private void OnLeaderboardFindResult(LeaderboardFindResult_t result, bool ioFailure)
	{
		if (this.currentRequest == null)
		{
			return;
		}
		if (ioFailure || result.m_bLeaderboardFound == 0)
		{
			this.EndLeaderboardRequest(false);
			return;
		}
		this.currentRequest.leaderboard.PlatformId = (ulong)result.m_hSteamLeaderboard;
		this.currentRequest.leaderboard.Count = SteamUserStats.GetLeaderboardEntryCount(result.m_hSteamLeaderboard);
		this.EndLeaderboardRequest(true);
	}

	// Token: 0x06001FBE RID: 8126 RVA: 0x000D036C File Offset: 0x000CE56C
	[MonoPInvokeCallback(typeof(Action<LeaderboardScoreUploaded_t, bool>))]
	private void OnLeaderboardScoreUploaded(LeaderboardScoreUploaded_t result, bool ioFailure)
	{
		if (this.currentRequest == null)
		{
			return;
		}
		if (ioFailure || result.m_bSuccess == 0 || this.currentRequest.leaderboard.PlatformId != (ulong)result.m_hSteamLeaderboard)
		{
			return;
		}
		if (result.m_bScoreChanged != 0)
		{
			LeaderboardEntry leaderboardEntry = new LeaderboardEntry(SteamFriends.GetPersonaName(), LeaderboardEntryType.LOCAL, result.m_nScore, (long)result.m_nGlobalRankNew);
			this.currentRequest.leaderboard.AddEntry(leaderboardEntry);
		}
		this.EndLeaderboardRequest(true);
	}

	// Token: 0x06001FBF RID: 8127 RVA: 0x000D03E4 File Offset: 0x000CE5E4
	[MonoPInvokeCallback(typeof(Action<LeaderboardScoresDownloaded_t, bool>))]
	private void OnLeaderboardScoresDownloaded(LeaderboardScoresDownloaded_t result, bool ioFailure)
	{
		if (this.currentRequest == null)
		{
			global::Metro.Debug.Log("Steam: No request during OnLeaderboardScoresDownloaded.");
			return;
		}
		if (ioFailure || this.currentRequest.leaderboard.PlatformId != (ulong)result.m_hSteamLeaderboard)
		{
			if (ioFailure)
			{
				global::Metro.Debug.Log("Steam: I/O failure during OnLeaderboardScoresDownloaded.");
			}
			else
			{
				global::Metro.Debug.Log("Steam: Invalid request for OnLeaderboardScoresDownloaded. Had {0} ('{1}''), was expecting {2}.", new object[]
				{
					this.currentRequest.leaderboard.PlatformId,
					this.currentRequest.leaderboard.Id,
					result.m_hSteamLeaderboard
				});
			}
			this.EndLeaderboardRequest(false);
			return;
		}
		string text = this.currentRequest.leaderboard.Id;
		if (this.currentRequest.leaderboard.Id.Contains("ugc-"))
		{
			text = text.Substring(0, text.LastIndexOf('-'));
		}
		global::Metro.Debug.Log("Steam: Received {0} result(s) for leaderboard '{1}'.", new object[] { result.m_cEntryCount, text });
		if (result.m_cEntryCount > 0)
		{
			for (int i = 0; i < result.m_cEntryCount; i++)
			{
				LeaderboardEntry_t leaderboardEntry_t;
				if (!SteamUserStats.GetDownloadedLeaderboardEntry(result.m_hSteamLeaderboardEntries, i, out leaderboardEntry_t, null, 0))
				{
					global::Metro.Debug.Log("Steam: Unable to get entry {0}.", new object[] { i });
				}
				else
				{
					LeaderboardEntryType leaderboardEntryType = LeaderboardEntryType.GLOBAL;
					if (leaderboardEntry_t.m_steamIDUser == SteamUser.GetSteamID())
					{
						leaderboardEntryType = LeaderboardEntryType.LOCAL;
					}
					else if (SteamFriends.GetFriendRelationship(leaderboardEntry_t.m_steamIDUser) == EFriendRelationship.k_EFriendRelationshipFriend)
					{
						leaderboardEntryType = LeaderboardEntryType.FRIEND;
					}
					LeaderboardEntry leaderboardEntry = new LeaderboardEntry(SteamFriends.GetFriendPersonaName(leaderboardEntry_t.m_steamIDUser), leaderboardEntryType, leaderboardEntry_t.m_nScore, (long)leaderboardEntry_t.m_nGlobalRank);
					leaderboardEntry.Id = leaderboardEntry_t.m_steamIDUser.ToString();
					this.currentRequest.leaderboard.AddEntry(leaderboardEntry);
				}
			}
		}
		this.EndLeaderboardRequest(true);
	}

	// Token: 0x06001FC0 RID: 8128 RVA: 0x000D05AD File Offset: 0x000CE7AD
	public override bool WriteProfileToCloud(byte[] profileData)
	{
		return this.WriteToCloud("profile.json", profileData);
	}

	// Token: 0x170007DB RID: 2011
	// (get) Token: 0x06001FC1 RID: 8129 RVA: 0x0000F230 File Offset: 0x0000D430
	public override bool CanStoreArchivesInCloud
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001FC2 RID: 8130 RVA: 0x000D05BB File Offset: 0x000CE7BB
	public override bool WriteGameArchiveToCloud(byte[] archiveData)
	{
		return this.WriteToCloud("savegame.dat", archiveData);
	}

	// Token: 0x06001FC3 RID: 8131 RVA: 0x000D05C9 File Offset: 0x000CE7C9
	public override bool DeleteGameArchiveFromCloud(string deviceId)
	{
		if (!this.started)
		{
			return false;
		}
		if (!SteamRemoteStorage.FileDelete("savegame.dat"))
		{
			global::Metro.Debug.Log("Steam: Failed to delete cloud file '{0}'.", new object[] { "savegame.dat" });
			return false;
		}
		return true;
	}

	// Token: 0x06001FC4 RID: 8132 RVA: 0x000D05FC File Offset: 0x000CE7FC
	private bool WriteToCloud(string filename, byte[] data)
	{
		if (!this.started)
		{
			return false;
		}
		if (!SteamRemoteStorage.FileWrite(filename, data, data.Length))
		{
			global::Metro.Debug.Log("Steam: Failed to write cloud file '{0}' ({1} bytes).", new object[] { filename, data.Length });
			return false;
		}
		return true;
	}

	// Token: 0x06001FC5 RID: 8133 RVA: 0x000D0638 File Offset: 0x000CE838
	private byte[] ReadFromCloud(string filename)
	{
		if (!this.started)
		{
			return null;
		}
		int fileSize = SteamRemoteStorage.GetFileSize(filename);
		if (fileSize <= 0)
		{
			global::Metro.Debug.Log("Steam: Cloud file '{0}' not found, or has a length of zero.", new object[] { filename });
			return null;
		}
		byte[] array = new byte[fileSize];
		int num = SteamRemoteStorage.FileRead(filename, array, fileSize);
		if (num != fileSize)
		{
			global::Metro.Debug.Log("Steam: Expected to read {0} bytes from cloud file '{1}'; only read {2}.", new object[] { fileSize, filename, num });
			return null;
		}
		return array;
	}

	// Token: 0x06001FC6 RID: 8134 RVA: 0x000D06B0 File Offset: 0x000CE8B0
	public override bool SaveScreenshot(Texture2D screenshot, CityDefinition city, string tag)
	{
		if (!this.started)
		{
			return base.SaveScreenshot(screenshot, city, tag);
		}
		Color32[] pixels = screenshot.GetPixels32();
		if (pixels == null)
		{
			return false;
		}
		byte[] array = new byte[pixels.Length * 3];
		for (int i = 0; i < pixels.Length; i++)
		{
			int num = i / screenshot.width;
			int num2 = i - num * screenshot.width;
			num = screenshot.height - 1 - num;
			int num3 = num * screenshot.width + num2;
			array[i * 3] = pixels[num3].r;
			array[i * 3 + 1] = pixels[num3].g;
			array[i * 3 + 2] = pixels[num3].b;
		}
		ScreenshotHandle screenshotHandle = SteamScreenshots.WriteScreenshot(array, (uint)array.Length, screenshot.width, screenshot.height);
		if (screenshotHandle == ScreenshotHandle.Invalid)
		{
			return false;
		}
		if (city != null)
		{
			SteamScreenshots.SetLocation(screenshotHandle, city.LocalizedName.localString);
		}
		return true;
	}

	// Token: 0x170007DC RID: 2012
	// (get) Token: 0x06001FC7 RID: 8135 RVA: 0x000D079B File Offset: 0x000CE99B
	public override LocalizedString ScreenshotMessage
	{
		get
		{
			if (!this.started)
			{
				return base.ScreenshotMessage;
			}
			return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.SCREENSHOT_SAVED_TO_STEAM);
		}
	}

	// Token: 0x170007DD RID: 2013
	// (get) Token: 0x06001FC8 RID: 8136 RVA: 0x000D07C5 File Offset: 0x000CE9C5
	// (set) Token: 0x06001FC9 RID: 8137 RVA: 0x000D07DF File Offset: 0x000CE9DF
	private bool IsCloudEnabled
	{
		get
		{
			return this.started && SteamRemoteStorage.IsCloudEnabledForAccount() && SteamRemoteStorage.IsCloudEnabledForApp();
		}
		set
		{
			if (this.started)
			{
				SteamRemoteStorage.SetCloudEnabledForApp(value);
			}
		}
	}

	// Token: 0x170007DE RID: 2014
	// (get) Token: 0x06001FCA RID: 8138 RVA: 0x0000F230 File Offset: 0x0000D430
	public override bool HasMiniversaryLink
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170007DF RID: 2015
	// (get) Token: 0x06001FCB RID: 8139 RVA: 0x000D07EF File Offset: 0x000CE9EF
	public override StringId MiniversaryCrossPromoStringId
	{
		get
		{
			return StringId.EVERGREEN_CROSS_PROMOTION_STEAM;
		}
	}

	// Token: 0x06001FCC RID: 8140 RVA: 0x000D07F6 File Offset: 0x000CE9F6
	public override void FollowMiniversaryLink()
	{
		Application.OpenURL("https://store.steampowered.com/app/1127500/Mini_Motorways/?utm_source=game&utm_campaign=evergreen&utm_medium=button");
	}

	// Token: 0x06001FCD RID: 8141 RVA: 0x000D0802 File Offset: 0x000CEA02
	[MonoPInvokeCallback(typeof(Action<int, StringBuilder>))]
	private static void DebugTextHook(int severity, StringBuilder debugText)
	{
		global::UnityEngine.Debug.LogWarning(debugText.ToString());
	}

	// Token: 0x06001FCE RID: 8142 RVA: 0x0000F230 File Offset: 0x0000D430
	public override bool SupportsUgc()
	{
		return true;
	}

	// Token: 0x06001FCF RID: 8143 RVA: 0x000D0810 File Offset: 0x000CEA10
	private void InitSteamUgc()
	{
		this.SteamUgcPaths = new List<string>();
		uint numSubscribedItems = SteamUGC.GetNumSubscribedItems();
		PublishedFileId_t[] array = new PublishedFileId_t[numSubscribedItems];
		SteamUGC.GetSubscribedItems(array, numSubscribedItems);
		foreach (PublishedFileId_t publishedFileId_t in array)
		{
			uint itemState = SteamUGC.GetItemState(publishedFileId_t);
			ulong num;
			string text;
			uint num2;
			if ((itemState & 4U) == 4U && (itemState & 2U) != 2U && SteamUGC.GetItemInstallInfo(publishedFileId_t, out num, out text, 260U, out num2))
			{
				this.SteamUgcPaths.Add(text);
			}
		}
	}

	// Token: 0x06001FD0 RID: 8144 RVA: 0x000D088C File Offset: 0x000CEA8C
	public override List<string> GetUgcPaths()
	{
		List<string> ugcPaths = base.GetUgcPaths();
		if (this.SteamUgcPaths != null)
		{
			ugcPaths.AddRange(this.SteamUgcPaths);
		}
		return ugcPaths;
	}

	// Token: 0x170007E0 RID: 2016
	// (get) Token: 0x06001FD1 RID: 8145 RVA: 0x0000F230 File Offset: 0x0000D430
	public override bool CanUploadUgc
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001FD2 RID: 8146 RVA: 0x000D08B8 File Offset: 0x000CEAB8
	public override bool SubscribedToUgc(string publishedFieldId)
	{
		if (!this.started || !SteamAPI.IsSteamRunning() || !SteamUser.BLoggedOn())
		{
			return true;
		}
		uint numSubscribedItems = SteamUGC.GetNumSubscribedItems();
		PublishedFileId_t[] array = new PublishedFileId_t[numSubscribedItems];
		uint subscribedItems = SteamUGC.GetSubscribedItems(array, numSubscribedItems);
		for (uint num = 0U; num < subscribedItems; num += 1U)
		{
			if (array[(int)num].ToString().Equals(publishedFieldId))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001FD3 RID: 8147 RVA: 0x000D091C File Offset: 0x000CEB1C
	public override void VisitUgc(CityDefinition ugcCity)
	{
		if (!ugcCity.FromSteam)
		{
			return;
		}
		Dictionary<string, string> steamItemInfo = ugcCity.SteamItemInfo;
		if (steamItemInfo != null && steamItemInfo.ContainsKey("publishFieldId"))
		{
			Application.OpenURL(string.Format("steam://openurl/https://steamcommunity.com/sharedfiles/filedetails/?id={0}", steamItemInfo["publishFieldId"]));
		}
	}

	// Token: 0x06001FD4 RID: 8148 RVA: 0x000D0964 File Offset: 0x000CEB64
	public override bool UploadUgc(CityDefinition ugcCity)
	{
		if (ugcCity.IsUgc && !ugcCity.FromSteam)
		{
			if (!this.started || !SteamAPI.IsSteamRunning() || !SteamUser.BLoggedOn())
			{
				LocalizedString @string = LocaleDatabase.Instance.CurrentLocale.GetString(new StringKey(StringId.UGC_STEAM_NOT_LOGGED_IN, new Dictionary<StringParameterId, string> { 
				{
					StringParameterId.CITY,
					ugcCity.CustomName.localString
				} }));
				NotificationSystem.Instance.AddNotification(@string, NotificationSystem.Position.TOP_CENTRE, null);
				return false;
			}
			Dictionary<string, string> steamItemInfo = ugcCity.SteamItemInfo;
			if (steamItemInfo != null)
			{
				if (!steamItemInfo.ContainsKey("publishFieldId"))
				{
					this.AddUgcRequest(SteamPlatform.UgcRequest.CreateUgcRequest(ugcCity));
					LocalizedString string2 = LocaleDatabase.Instance.CurrentLocale.GetString(new StringKey(StringId.UGC_UPLOAD_STARTED, new Dictionary<StringParameterId, string> { 
					{
						StringParameterId.CITY,
						ugcCity.CustomName.localString
					} }));
					NotificationSystem.Instance.AddNotification(string2, NotificationSystem.Position.TOP_CENTRE, null);
					return true;
				}
				string text;
				steamItemInfo.TryGetValue("publishFieldId", out text);
				if (text == null)
				{
					global::Metro.Debug.Log("Failed to access publishFieldId value.");
					return false;
				}
				PublishedFileId_t publishedFileId_t = new PublishedFileId_t(ulong.Parse(text));
				this.AddUgcRequest(SteamPlatform.UgcRequest.SubmitUgcRequest(ugcCity, publishedFileId_t, false));
				LocalizedString string3 = LocaleDatabase.Instance.CurrentLocale.GetString(new StringKey(StringId.UGC_UPDATE_STARTED, new Dictionary<StringParameterId, string> { 
				{
					StringParameterId.CITY,
					ugcCity.CustomName.localString
				} }));
				NotificationSystem.Instance.AddNotification(string3, NotificationSystem.Position.TOP_CENTRE, null);
				return true;
			}
			else
			{
				global::Metro.Debug.Log("{0} is missing Steam upload info.", new object[] { ugcCity.Id });
			}
		}
		return false;
	}

	// Token: 0x06001FD5 RID: 8149 RVA: 0x000D0ADC File Offset: 0x000CECDC
	private bool StartUgcRequest(SteamPlatform.UgcRequest request)
	{
		if (request.type == SteamPlatform.UgcRequest.Type.CREATE)
		{
			SteamAPICall_t steamAPICall_t = SteamUGC.CreateItem(this.appId, EWorkshopFileType.k_EWorkshopFileTypeFirst);
			this.createUgcItemCallback.Set(steamAPICall_t, null);
			this.currentUgcRequest = request;
			return true;
		}
		if (request.type != SteamPlatform.UgcRequest.Type.SUBMIT)
		{
			return false;
		}
		UGCUpdateHandle_t ugcupdateHandle_t = SteamUGC.StartItemUpdate(this.appId, request.ugcId);
		string fullPath;
		if (!request.cityDefinition.SteamItemInfo.TryGetValue("itemContent", out fullPath))
		{
			global::Metro.Debug.Log("Steam: Failed to find itemContent when initializing SUBMIT request.");
			return false;
		}
		fullPath = Path.GetFullPath(fullPath);
		SteamUGC.SetItemContent(ugcupdateHandle_t, fullPath);
		string text;
		if (!request.cityDefinition.SteamItemInfo.TryGetValue("itemTitle", out text))
		{
			global::Metro.Debug.Log("Steam: Failed to find itemTitle when initializing SUBMIT request.");
			return false;
		}
		SteamUGC.SetItemTitle(ugcupdateHandle_t, text);
		string text2;
		if (!request.cityDefinition.SteamItemInfo.TryGetValue("itemDescription", out text2))
		{
			global::Metro.Debug.Log("Steam: Failed to find itemDescription when initializing SUBMIT request.");
			return false;
		}
		SteamUGC.SetItemDescription(ugcupdateHandle_t, text2);
		string text3 = Path.Combine(fullPath, "preview.jpg");
		if (!File.Exists(text3))
		{
			text3 = Path.Combine(fullPath, "preview.png");
		}
		if (!File.Exists(text3))
		{
			text3 = Path.Combine(fullPath, "preview.gif");
		}
		if (request.cityDefinition.SteamItemInfo.ContainsKey("itemPreview"))
		{
			request.cityDefinition.SteamItemInfo.TryGetValue("itemPreview", out text3);
		}
		if (!File.Exists(text3))
		{
			LocalizedString @string = LocaleDatabase.Instance.CurrentLocale.GetString(new StringKey(StringId.UGC_UPLOAD_NO_PREVIEW_FILE, new Dictionary<StringParameterId, string> { 
			{
				StringParameterId.CITY,
				request.cityDefinition.LocalName.localString
			} }));
			NotificationSystem.Instance.AddNotification(@string, NotificationSystem.Position.TOP_CENTRE, null);
			global::Metro.Debug.Log("Steam: Failed to find preview image when initializing SUBMIT request. Make sure it's in your city folder. Accepted formats are .jpg, .png, .gif.");
			return false;
		}
		SteamUGC.SetItemPreview(ugcupdateHandle_t, text3);
		string text4;
		if (request.cityDefinition.SteamItemInfo.TryGetValue("itemTags", out text4))
		{
			string[] array = text4.Split(',', StringSplitOptions.None);
			SteamUGC.SetItemTags(ugcupdateHandle_t, array);
		}
		string text5 = "Updated through the SteamPlatform";
		if (request.cityDefinition.SteamItemInfo.ContainsKey("itemChangelog"))
		{
			request.cityDefinition.SteamItemInfo.TryGetValue("itemChangelog", out text5);
		}
		SteamAPICall_t steamAPICall_t2 = SteamUGC.SubmitItemUpdate(ugcupdateHandle_t, text5);
		this.submitUgcItemCallback.Set(steamAPICall_t2, null);
		this.currentUgcRequest = request;
		return true;
	}

	// Token: 0x06001FD6 RID: 8150 RVA: 0x000D0D14 File Offset: 0x000CEF14
	private void EndUgcRequest(bool success)
	{
		if (this.currentUgcRequest == null)
		{
			return;
		}
		if (success && this.currentUgcRequest.type == SteamPlatform.UgcRequest.Type.SUBMIT)
		{
			LocalizedString localizedString;
			if (this.currentUgcRequest.newUpload)
			{
				localizedString = LocaleDatabase.Instance.CurrentLocale.GetString(new StringKey(StringId.UGC_UPLOAD_SUCCESS, new Dictionary<StringParameterId, string> { 
				{
					StringParameterId.CITY,
					this.currentUgcRequest.cityDefinition.CustomName.localString
				} }));
			}
			else
			{
				localizedString = LocaleDatabase.Instance.CurrentLocale.GetString(new StringKey(StringId.UGC_UPDATE_SUCCESS, new Dictionary<StringParameterId, string> { 
				{
					StringParameterId.CITY,
					this.currentUgcRequest.cityDefinition.CustomName.localString
				} }));
			}
			NotificationSystem.Instance.AddNotification(localizedString, NotificationSystem.Position.TOP_CENTRE, null);
		}
		this.currentUgcRequest = null;
	}

	// Token: 0x06001FD7 RID: 8151 RVA: 0x000D0DDC File Offset: 0x000CEFDC
	private void AddUgcRequest(SteamPlatform.UgcRequest request)
	{
		this.ugcRequests.Add(request);
	}

	// Token: 0x06001FD8 RID: 8152 RVA: 0x000D0DEA File Offset: 0x000CEFEA
	private void NeedLegalAgreementNotification()
	{
		NotificationSystem.Instance.AddNotification(LocaleDatabase.Instance.CurrentLocale.GetString(new StringKey(StringId.UGC_UPLOAD_ACCEPT_WORKSHOP_AGREEMENT, null)), NotificationSystem.Position.TOP_CENTRE, "https://steamcommunity.com/workshop/workshoplegalagreement/");
	}

	// Token: 0x06001FD9 RID: 8153 RVA: 0x000D0E18 File Offset: 0x000CF018
	private void UploadErrorNotification(StringId stringId, string cityName, string errorCode)
	{
		LocalizedString @string = LocaleDatabase.Instance.CurrentLocale.GetString(new StringKey(stringId, new Dictionary<StringParameterId, string>
		{
			{
				StringParameterId.CITY,
				cityName
			},
			{
				StringParameterId.UGC_ERROR,
				errorCode
			}
		}));
		NotificationSystem.Instance.AddNotification(@string, NotificationSystem.Position.TOP_CENTRE, null);
	}

	// Token: 0x06001FDA RID: 8154 RVA: 0x000D0E60 File Offset: 0x000CF060
	private void OnCreateUgcItem(CreateItemResult_t result, bool ioFailure)
	{
		if (this.currentUgcRequest == null)
		{
			return;
		}
		if (ioFailure || result.m_eResult != EResult.k_EResultOK)
		{
			if (ioFailure)
			{
				global::Metro.Debug.Log("Steam: I/O failure during OnCreateUgcItem.");
			}
			else
			{
				this.UploadErrorNotification(StringId.UGC_UPLOAD_CREATE_FAILURE, this.currentUgcRequest.cityDefinition.CustomName.localString, result.m_eResult.ToString());
				global::Metro.Debug.Log("Steam: Invalid request during OnCreateUgcItem. Received result: {0}", new object[] { result.m_eResult.ToString() });
			}
			this.EndUgcRequest(false);
			return;
		}
		global::Metro.Debug.Log("Steam: Successfully created new UGC item with ID: {0}", new object[] { result.m_nPublishedFileId.ToString() });
		this.currentUgcRequest.cityDefinition.UpdateSteamJsonId(result.m_nPublishedFileId.ToString());
		if (result.m_bUserNeedsToAcceptWorkshopLegalAgreement)
		{
			this.NeedLegalAgreementNotification();
			global::Metro.Debug.Log("Steam: User needs to accept Steam Workshop Legal Agreement");
		}
		this.AddUgcRequest(SteamPlatform.UgcRequest.SubmitUgcRequest(this.currentUgcRequest.cityDefinition, result.m_nPublishedFileId, true));
		this.EndUgcRequest(true);
	}

	// Token: 0x06001FDB RID: 8155 RVA: 0x000D0F74 File Offset: 0x000CF174
	private void OnSubmitUgcItem(SubmitItemUpdateResult_t result, bool ioFailure)
	{
		if (this.currentUgcRequest == null)
		{
			return;
		}
		if (ioFailure || result.m_eResult != EResult.k_EResultOK)
		{
			if (ioFailure)
			{
				global::Metro.Debug.Log("Steam: I/O failure during OnSubmitUgcItem.");
			}
			else if (result.m_eResult == EResult.k_EResultInvalidParam)
			{
				this.UploadErrorNotification(StringId.UGC_UPLOAD_NO_PREVIEW, this.currentUgcRequest.cityDefinition.CustomName.localString, result.m_eResult.ToString());
				global::Metro.Debug.Log("Steam: Invalid request during OnSubmitUgcItem. Received result: {0}", new object[] { result.m_eResult.ToString() });
			}
			else if (result.m_eResult == EResult.k_EResultFileNotFound)
			{
				global::Metro.Debug.Log("Steam: Invalid request during OnSubmitUgcItem. Received result: {0}", new object[] { result.m_eResult.ToString() });
				if (!this.currentUgcRequest.newUpload)
				{
					global::Metro.Debug.Log("Steam: Attempting to re-upload UGC item with new ID.");
					this.AddUgcRequest(SteamPlatform.UgcRequest.CreateUgcRequest(this.currentUgcRequest.cityDefinition));
				}
				else
				{
					this.UploadErrorNotification(StringId.UGC_UPLOAD_PERMISSIONS, this.currentUgcRequest.cityDefinition.CustomName.localString, result.m_eResult.ToString());
				}
			}
			else if (result.m_eResult == EResult.k_EResultLimitExceeded)
			{
				this.UploadErrorNotification(StringId.UGC_UPLOAD_PREVIEW_TOO_BIG, this.currentUgcRequest.cityDefinition.CustomName.localString, result.m_eResult.ToString());
				global::Metro.Debug.Log("Steam: Invalid request during OnSubmitUgcItem. Received result: {0}", new object[] { result.m_eResult.ToString() });
			}
			else
			{
				this.UploadErrorNotification(StringId.UGC_UPLOAD_SUBMIT_FAILURE, this.currentUgcRequest.cityDefinition.CustomName.localString, result.m_eResult.ToString());
				global::Metro.Debug.Log("Steam: Invalid request during OnSubmitUgcItem. Received result: {0}", new object[] { result.m_eResult.ToString() });
			}
			this.EndUgcRequest(false);
			return;
		}
		global::Metro.Debug.Log("Steam: Successfully updated UGC item with ID: {0}", new object[] { result.m_nPublishedFileId.ToString() });
		if (result.m_bUserNeedsToAcceptWorkshopLegalAgreement)
		{
			this.NeedLegalAgreementNotification();
			global::Metro.Debug.Log("Steam: User needs to accept Steam Workshop Legal Agreement");
		}
		this.EndUgcRequest(true);
	}

	// Token: 0x06001FDC RID: 8156 RVA: 0x000D11B4 File Offset: 0x000CF3B4
	public override void StartPlaytimeTracking(CityDefinition city)
	{
		if (this.started && SteamAPI.IsSteamRunning() && SteamUser.BLoggedOn() && city.IsUgc && city.FromSteam && city.SteamItemInfo.ContainsKey("publishFieldId"))
		{
			string text;
			city.SteamItemInfo.TryGetValue("publishFieldId", out text);
			if (text != null)
			{
				PublishedFileId_t publishedFileId_t = new PublishedFileId_t(ulong.Parse(text));
				SteamUGC.StartPlaytimeTracking(new PublishedFileId_t[] { publishedFileId_t }, 1U);
				this.activePlaytimeIds.Add(publishedFileId_t);
				global::Metro.Debug.Log("SteamPlatform: Started tracking playtime for UGC item {0}", new object[] { text });
			}
		}
	}

	// Token: 0x06001FDD RID: 8157 RVA: 0x000D1258 File Offset: 0x000CF458
	public override void StopPlaytimeTracking()
	{
		if (this.started && SteamAPI.IsSteamRunning() && SteamUser.BLoggedOn())
		{
			SteamUGC.StopPlaytimeTrackingForAllItems();
			global::Metro.Debug.Log("SteamPlatform: Stopped tracking playtime for {0} UGC items", new object[] { this.activePlaytimeIds.Count });
			this.activePlaytimeIds.Clear();
		}
	}

	// Token: 0x06001FDE RID: 8158 RVA: 0x000D12B0 File Offset: 0x000CF4B0
	public override void StopPlaytimeTracking(CityDefinition city)
	{
		if (this.started && SteamAPI.IsSteamRunning() && SteamUser.BLoggedOn() && city.IsUgc && city.FromSteam && city.SteamItemInfo.ContainsKey("publishFieldId"))
		{
			string text;
			city.SteamItemInfo.TryGetValue("publishFieldId", out text);
			if (text != null)
			{
				PublishedFileId_t publishedFileId_t = new PublishedFileId_t(ulong.Parse(text));
				SteamUGC.StopPlaytimeTracking(new PublishedFileId_t[] { publishedFileId_t }, 1U);
				for (int i = this.activePlaytimeIds.Count; i >= 0; i--)
				{
					if (this.activePlaytimeIds[i].m_PublishedFileId.Equals(publishedFileId_t.m_PublishedFileId))
					{
						this.activePlaytimeIds.RemoveAt(i);
					}
				}
				this.activePlaytimeIds.Add(publishedFileId_t);
				global::Metro.Debug.Log("SteamPlatform: Stopped tracking playtime for UGC item {0}", new object[] { text });
			}
		}
	}

	// Token: 0x0400155C RID: 5468
	private bool started;

	// Token: 0x0400155D RID: 5469
	private bool hasSyncedProfile;

	// Token: 0x0400155E RID: 5470
	private bool hasSyncedHighScores;

	// Token: 0x0400155F RID: 5471
	private bool hasSyncedCloud;

	// Token: 0x04001560 RID: 5472
	private List<SteamPlatform.LeaderboardRequest> leaderboardRequests = new List<SteamPlatform.LeaderboardRequest>();

	// Token: 0x04001561 RID: 5473
	private SteamPlatform.LeaderboardRequest currentRequest;

	// Token: 0x04001562 RID: 5474
	private bool isRequestModifyingLeaderboard;

	// Token: 0x04001563 RID: 5475
	private SteamAPIWarningMessageHook_t warningMessageHook;

	// Token: 0x04001564 RID: 5476
	private CallResult<LeaderboardFindResult_t> leaderboardFindResultCallback;

	// Token: 0x04001565 RID: 5477
	private CallResult<LeaderboardScoreUploaded_t> leaderboardScoreUploadedCallback;

	// Token: 0x04001566 RID: 5478
	private CallResult<LeaderboardScoresDownloaded_t> leaderboardScoresDownloadedCallback;

	// Token: 0x04001567 RID: 5479
	private List<SteamPlatform.UgcRequest> ugcRequests = new List<SteamPlatform.UgcRequest>();

	// Token: 0x04001568 RID: 5480
	private SteamPlatform.UgcRequest currentUgcRequest;

	// Token: 0x04001569 RID: 5481
	private CallResult<CreateItemResult_t> createUgcItemCallback;

	// Token: 0x0400156A RID: 5482
	private CallResult<SubmitItemUpdateResult_t> submitUgcItemCallback;

	// Token: 0x0400156B RID: 5483
	private AppId_t appId = new AppId_t(287980U);

	// Token: 0x0400156C RID: 5484
	private List<PublishedFileId_t> activePlaytimeIds = new List<PublishedFileId_t>();

	// Token: 0x0400156D RID: 5485
	private List<string> SteamUgcPaths;

	// Token: 0x020002F0 RID: 752
	private class LeaderboardRequest
	{
		// Token: 0x06001FE0 RID: 8160 RVA: 0x000D13DE File Offset: 0x000CF5DE
		public static SteamPlatform.LeaderboardRequest FindRequest(Leaderboard leaderboard)
		{
			return new SteamPlatform.LeaderboardRequest
			{
				leaderboard = leaderboard,
				type = SteamPlatform.LeaderboardRequest.Type.FIND,
				lowPriority = false
			};
		}

		// Token: 0x06001FE1 RID: 8161 RVA: 0x000D13FA File Offset: 0x000CF5FA
		public static SteamPlatform.LeaderboardRequest UploadScoreRequest(Leaderboard leaderboard, int score, int dayCount, bool force)
		{
			return new SteamPlatform.LeaderboardRequest
			{
				leaderboard = leaderboard,
				type = SteamPlatform.LeaderboardRequest.Type.UPLOAD,
				score = score,
				dayCount = dayCount,
				force = force,
				lowPriority = false
			};
		}

		// Token: 0x06001FE2 RID: 8162 RVA: 0x000D142B File Offset: 0x000CF62B
		public static SteamPlatform.LeaderboardRequest DownloadScoresRequest(Leaderboard leaderboard, ELeaderboardDataRequest dataRequest, bool lowPriority = false)
		{
			return new SteamPlatform.LeaderboardRequest
			{
				leaderboard = leaderboard,
				type = SteamPlatform.LeaderboardRequest.Type.DOWNLOAD,
				dataRequest = dataRequest,
				lowPriority = lowPriority
			};
		}

		// Token: 0x0400156E RID: 5486
		public Leaderboard leaderboard;

		// Token: 0x0400156F RID: 5487
		public SteamPlatform.LeaderboardRequest.Type type;

		// Token: 0x04001570 RID: 5488
		public int score;

		// Token: 0x04001571 RID: 5489
		public int dayCount;

		// Token: 0x04001572 RID: 5490
		public bool force;

		// Token: 0x04001573 RID: 5491
		public bool lowPriority;

		// Token: 0x04001574 RID: 5492
		public ELeaderboardDataRequest dataRequest;

		// Token: 0x020002F1 RID: 753
		public enum Type
		{
			// Token: 0x04001576 RID: 5494
			FIND,
			// Token: 0x04001577 RID: 5495
			UPLOAD,
			// Token: 0x04001578 RID: 5496
			DOWNLOAD,
			// Token: 0x04001579 RID: 5497
			DOWNLOAD_LOCAL
		}
	}

	// Token: 0x020002F2 RID: 754
	private class UgcRequest
	{
		// Token: 0x06001FE4 RID: 8164 RVA: 0x000D144E File Offset: 0x000CF64E
		public static SteamPlatform.UgcRequest CreateUgcRequest(CityDefinition cityDefinition)
		{
			return new SteamPlatform.UgcRequest
			{
				cityDefinition = cityDefinition,
				type = SteamPlatform.UgcRequest.Type.CREATE,
				newUpload = true
			};
		}

		// Token: 0x06001FE5 RID: 8165 RVA: 0x000D146A File Offset: 0x000CF66A
		public static SteamPlatform.UgcRequest SubmitUgcRequest(CityDefinition cityDefinition, PublishedFileId_t ugcId, bool newUpload = false)
		{
			return new SteamPlatform.UgcRequest
			{
				cityDefinition = cityDefinition,
				type = SteamPlatform.UgcRequest.Type.SUBMIT,
				ugcId = ugcId,
				newUpload = newUpload
			};
		}

		// Token: 0x0400157A RID: 5498
		public CityDefinition cityDefinition;

		// Token: 0x0400157B RID: 5499
		public SteamPlatform.UgcRequest.Type type;

		// Token: 0x0400157C RID: 5500
		public bool newUpload;

		// Token: 0x0400157D RID: 5501
		public PublishedFileId_t ugcId;

		// Token: 0x0400157E RID: 5502
		public bool lowPriority;

		// Token: 0x020002F3 RID: 755
		public enum Type
		{
			// Token: 0x04001580 RID: 5504
			CREATE,
			// Token: 0x04001581 RID: 5505
			SUBMIT
		}
	}
}
