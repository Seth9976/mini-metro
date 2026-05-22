using System;
using System.Collections;
using System.Collections.Generic;
using Metro;
using PlayFab.ClientModels;
using UI;
using UnityEngine;

// Token: 0x020002A6 RID: 678
public class GooglePlayPlatform : AndroidPlatform
{
	// Token: 0x1700077A RID: 1914
	// (get) Token: 0x06001D8F RID: 7567 RVA: 0x000C8041 File Offset: 0x000C6241
	public bool IsAuthenticated
	{
		get
		{
			return this.started && this.isAvailable;
		}
	}

	// Token: 0x06001D90 RID: 7568 RVA: 0x000C8054 File Offset: 0x000C6254
	public override bool Start()
	{
		base.Start();
		base.Id = "googleplay";
		base.HistogramPlatformId = "playfab";
		base.RateURL = "market://details?id=nz.co.codepoint.minimetro";
		base.UpdateRateURL();
		bool flag = false;
		this.started = GooglePlayAPI.Instance.Initialize(flag);
		if (this.started)
		{
			base.LeaderboardState = PlatformLeaderboardState.WaitingOnInitialization;
			this.Connect(GooglePlayAPI.AuthenticationStyle.SILENT);
		}
		else
		{
			base.LeaderboardState = PlatformLeaderboardState.NotAvailable;
		}
		return this.started;
	}

	// Token: 0x1700077B RID: 1915
	// (get) Token: 0x06001D91 RID: 7569 RVA: 0x000C80CC File Offset: 0x000C62CC
	public override bool CanGameStart
	{
		get
		{
			if (this._hasAlreadyPlayed || Profile.Instance.HasPlayedTutorial)
			{
				Profile.Instance.HasPlayedTutorial = true;
			}
			return Profile.Instance.HasPlayedTutorial || !Profile.Instance.SyncToCloud || (!this.isAuthenticating && !GooglePlayAPI.Instance.IsAuthenticated()) || GooglePlayAPI.Instance.IsCloudDataSynced();
		}
	}

	// Token: 0x06001D92 RID: 7570 RVA: 0x000C8134 File Offset: 0x000C6334
	public override void Update()
	{
		if (!this.started)
		{
			return;
		}
		bool flag = GooglePlayAPI.Instance.CanAuthenticate();
		bool flag2 = GooglePlayAPI.Instance.IsAuthenticated();
		bool isAuthenticated = PlayFabService.Instance.IsAuthenticated;
		if (this.forceStatusCheck || flag2 != this.isAvailable || flag != this.canAuthenticate || isAuthenticated != this.isPlayFabAvailable)
		{
			this.forceStatusCheck = false;
			this.canAuthenticate = flag;
			this.isAvailable = flag2;
			this.isPlayFabAvailable = isAuthenticated;
			if (this.isAvailable)
			{
				base.LeaderboardState = (this.isPlayFabAvailable ? PlatformLeaderboardState.Available : PlatformLeaderboardState.WaitingOnInitialization);
			}
			else if (this.isAuthenticating)
			{
				base.LeaderboardState = PlatformLeaderboardState.WaitingOnInitialization;
			}
			else if (this.canAuthenticate)
			{
				base.LeaderboardState = PlatformLeaderboardState.NotLoggedIn;
			}
			else
			{
				base.LeaderboardState = PlatformLeaderboardState.NotAvailable;
			}
		}
		if (!this.hasSyncedProfile && GooglePlayAPI.Instance.AreAchievementsAvailable)
		{
			AchievementDatabase.Instance.CheckPlatformIsSupported(GooglePlayPlatform.PlatformId);
			base.SyncAchievements();
			this.hasSyncedProfile = true;
		}
		if (!this.hasSyncedHighScores)
		{
			base.SyncHighScores();
			this.hasSyncedHighScores = true;
		}
		if (!this.hasSyncedCloud && GooglePlayAPI.Instance.IsCloudReady())
		{
			if (this.isCloudLoading)
			{
				byte[] dataLoadedFromCloud = GooglePlayAPI.Instance.GetDataLoadedFromCloud();
				if (dataLoadedFromCloud != null)
				{
					this._hasAlreadyPlayed = true;
					ProfileData profileData = ProfileData.FromJSON(dataLoadedFromCloud);
					if (profileData != null)
					{
						Profile.Instance.MergeCloudProfile(profileData);
					}
					Profile.Instance.Save();
				}
				else
				{
					this._hasAlreadyPlayed = false;
				}
				this.isCloudLoading = false;
				this.hasSyncedCloud = true;
			}
			else
			{
				this.isCloudLoading = true;
				GooglePlayAPI.Instance.LoadGameData();
			}
		}
		if (this.currentRequest != null && this.currentRequest.Finish(20f))
		{
			global::Metro.Debug.Log("GooglePlay: Request completed in {0}s.", new object[] { this.currentRequest.Age });
			if (this.currentRequest.leaderboard != null)
			{
				if (!this.currentRequest.DidSucceed)
				{
					this.ClearLeaderboardRequests(this.currentRequest.leaderboard);
					this.currentRequest.leaderboard.OnLoad(false);
				}
				else
				{
					Leaderboard leaderboard = this.currentRequest.leaderboard;
					if (this.isRequestModifyingLeaderboard && this.NextLeaderboard != leaderboard)
					{
						this.FinishLeaderboardLoad(leaderboard);
					}
				}
			}
			global::Metro.Debug.Log("GooglePlay: Finished request, ready to begin the next one.");
			this.currentRequest = null;
		}
		while (this.requests.Count > 0 && this.currentRequest == null && GooglePlayAPI.Instance.AreAchievementsAvailable)
		{
			GooglePlayPlatform.PlatformRequest platformRequest = this.requests[0];
			this.requests.RemoveAt(0);
			if (platformRequest.Start())
			{
				this.currentRequest = platformRequest;
				this.isRequestModifyingLeaderboard |= this.currentRequest.leaderboard != null && this.currentRequest.type > GooglePlayPlatform.PlatformRequest.Type.UploadScore;
			}
			else if (platformRequest.leaderboard != null && this.isRequestModifyingLeaderboard && this.NextLeaderboard != platformRequest.leaderboard)
			{
				this.FinishLeaderboardLoad(platformRequest.leaderboard);
			}
		}
		if (Time.frameCount % 120 == 0)
		{
			if (this.currentRequest != null)
			{
				global::Metro.Debug.Log("Current request: {0}", new object[] { this.currentRequest });
			}
			int num = 0;
			while (num < 5 && num < this.requests.Count)
			{
				global::Metro.Debug.Log("Scheduled request #{0}: {1}", new object[]
				{
					num + 1,
					this.requests[num]
				});
				num++;
			}
		}
		base.Update();
	}

	// Token: 0x06001D93 RID: 7571 RVA: 0x000C8498 File Offset: 0x000C6698
	public override void AddInterfaceToOptionsScreen(Panel optionsPanel)
	{
		base.AddInterfaceToOptionsScreen(optionsPanel);
		optionsPanel.AddPlatformConnectionWidget(StringId.GOOGLE_PLAY, PlatformConnectionStyle.OPTION, PlatformConnectionCapabilities.CONNECT).SignalConnectRequest += this.OnConnectionRequest;
	}

	// Token: 0x1700077C RID: 1916
	// (get) Token: 0x06001D94 RID: 7572 RVA: 0x00003D18 File Offset: 0x00001F18
	public override bool HasSocialLeaderboard
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700077D RID: 1917
	// (get) Token: 0x06001D95 RID: 7573 RVA: 0x0000F230 File Offset: 0x0000D430
	public override bool HasSurroundingDailyLeaderboard
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700077E RID: 1918
	// (get) Token: 0x06001D96 RID: 7574 RVA: 0x0000F230 File Offset: 0x0000D430
	public override bool ShowPersistentLeaderboardsNatively
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700077F RID: 1919
	// (get) Token: 0x06001D97 RID: 7575 RVA: 0x0000F230 File Offset: 0x0000D430
	public override bool UseHistogramEntryCount
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001D98 RID: 7576 RVA: 0x000C84C4 File Offset: 0x000C66C4
	public override string GetLeaderboardServiceId(Leaderboard leaderboard)
	{
		if (!leaderboard.IsDailyChallenge)
		{
			return base.Id;
		}
		return "playfab";
	}

	// Token: 0x17000780 RID: 1920
	// (get) Token: 0x06001D99 RID: 7577 RVA: 0x0000F230 File Offset: 0x0000D430
	public override bool MustStartWeekOnMonday
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001D9A RID: 7578 RVA: 0x000C84DA File Offset: 0x000C66DA
	public override bool UploadScore(Leaderboard leaderboard, int score, int dayCount, bool force = false)
	{
		if (!this.IsAuthenticated)
		{
			return false;
		}
		this.AddRequest(GooglePlayPlatform.PlatformRequest.UploadScoreRequest(leaderboard, score));
		return true;
	}

	// Token: 0x06001D9B RID: 7579 RVA: 0x000C84F4 File Offset: 0x000C66F4
	public override bool DownloadScores(Leaderboard leaderboard, bool lowPriority = false)
	{
		return this.IsAuthenticated && this.PopulateLeaderboard(leaderboard, false, lowPriority);
	}

	// Token: 0x06001D9C RID: 7580 RVA: 0x000C850C File Offset: 0x000C670C
	public override bool IsLeaderboardDownloading(Leaderboard leaderboard)
	{
		GooglePlayPlatform.PlatformRequest platformRequest = this.currentRequest;
		if (((platformRequest != null) ? platformRequest.leaderboard : null) == leaderboard)
		{
			return true;
		}
		using (List<GooglePlayPlatform.PlatformRequest>.Enumerator enumerator = this.requests.GetEnumerator())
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

	// Token: 0x06001D9D RID: 7581 RVA: 0x000C8580 File Offset: 0x000C6780
	public override bool CompleteAchievement(Achievement achievement, bool showNotification)
	{
		if (!this.IsAuthenticated)
		{
			return false;
		}
		global::Metro.Debug.Log("GooglePlayPlatform: Completing achievement '{0}'.", new object[] { achievement.Id });
		this.AddRequest(GooglePlayPlatform.PlatformRequest.AchievementRequest(achievement));
		return true;
	}

	// Token: 0x06001D9E RID: 7582 RVA: 0x000C85B2 File Offset: 0x000C67B2
	public override bool IsAchievementCompleted(AchievementDefinition achievement)
	{
		return this.IsAuthenticated && GooglePlayAPI.Instance.AreAchievementsAvailable && GooglePlayAPI.Instance.IsAchievementComplete(achievement.GetIdForPlatform(GooglePlayPlatform.PlatformId));
	}

	// Token: 0x06001D9F RID: 7583 RVA: 0x000C85E0 File Offset: 0x000C67E0
	private void AddRequest(GooglePlayPlatform.PlatformRequest request)
	{
		if (request.leaderboard != null)
		{
			global::Metro.Debug.Log("GooglePlay: Adding request {0} for leaderboard {1}.", new object[]
			{
				request.type,
				request.leaderboard.Id
			});
		}
		if (request.lowPriority)
		{
			this.requests.Add(request);
			return;
		}
		int num = 0;
		while (num < this.requests.Count && !this.requests[num].lowPriority)
		{
			num++;
		}
		this.requests.Insert(num, request);
	}

	// Token: 0x17000781 RID: 1921
	// (get) Token: 0x06001DA0 RID: 7584 RVA: 0x000C866C File Offset: 0x000C686C
	// (set) Token: 0x06001DA1 RID: 7585 RVA: 0x000C8674 File Offset: 0x000C6874
	public override bool IsIdleTimerDisabled
	{
		get
		{
			return this.isIdleTimerDisabled;
		}
		set
		{
			this.isIdleTimerDisabled = value;
			global::UnityEngine.Screen.sleepTimeout = (value ? (-1) : (-2));
		}
	}

	// Token: 0x06001DA2 RID: 7586 RVA: 0x000C868C File Offset: 0x000C688C
	private bool PopulateLeaderboard(Leaderboard leaderboard, bool force = false, bool lowPriority = false)
	{
		if (force || leaderboard.NeedsPopulating)
		{
			global::Metro.Debug.Log("GooglePlay: Populating leaderboard {0}.", new object[] { leaderboard.Id });
			leaderboard.Clear();
			this.AddRequest(GooglePlayPlatform.PlatformRequest.DownloadTopScoresRequest(leaderboard, lowPriority));
			if (leaderboard.IsDailyChallenge)
			{
				this.AddRequest(GooglePlayPlatform.PlatformRequest.DownloadSurroundingScoresRequest(leaderboard, lowPriority));
			}
		}
		return true;
	}

	// Token: 0x06001DA3 RID: 7587 RVA: 0x000C86E8 File Offset: 0x000C68E8
	private void FinishLeaderboardLoad(Leaderboard leaderboard)
	{
		global::Metro.Debug.Log("GooglePlay: Finishing leaderboard load for {0}.", new object[] { leaderboard.Id });
		this.isRequestModifyingLeaderboard = false;
		if (leaderboard.IsDailyChallenge)
		{
			if (leaderboard.Histogram.State == HistogramState.Ready && leaderboard.ServiceId == leaderboard.Histogram.ServiceId)
			{
				leaderboard.Count = leaderboard.Histogram.LeaderboardEntryCount;
			}
		}
		else
		{
			ulong leaderboardSize = GooglePlayAPI.Instance.GetLeaderboardSize(leaderboard.Id);
			leaderboard.Count = ((leaderboardSize > 2147483647UL) ? int.MaxValue : ((int)leaderboardSize));
		}
		leaderboard.OnLoad(true);
		base.SyncPlayerScore(leaderboard, true);
	}

	// Token: 0x06001DA4 RID: 7588 RVA: 0x000C8790 File Offset: 0x000C6990
	public override void AddLoginInterfaceToLeaderboard(Panel leaderboardPanel)
	{
		leaderboardPanel.AddPlatformConnectionWidget(new StringKey(StringId.LEADERBOARD_CONNECT_REQUEST, new Dictionary<StringParameterId, string> { 
		{
			StringParameterId.SERVICE,
			LocaleDatabase.Instance.CurrentLocale.IllativeFormat("Google Play")
		} }), PlatformConnectionStyle.LEADERBOARD, PlatformConnectionCapabilities.CONNECT | PlatformConnectionCapabilities.DISCONNECT).SignalConnectRequest += this.OnConnectionRequest;
	}

	// Token: 0x06001DA5 RID: 7589 RVA: 0x000C87E1 File Offset: 0x000C69E1
	private void OnConnectionRequest(PlatformConnectionWidget widget)
	{
		if (!this.IsAuthenticated)
		{
			this.Connect(GooglePlayAPI.AuthenticationStyle.MANUAL);
		}
	}

	// Token: 0x06001DA6 RID: 7590 RVA: 0x000C87F2 File Offset: 0x000C69F2
	private void Connect(GooglePlayAPI.AuthenticationStyle authenticationStyle = GooglePlayAPI.AuthenticationStyle.SILENT)
	{
		this.isAuthenticating = true;
		GooglePlayAPI.Instance.Authenticate(authenticationStyle, delegate(bool success)
		{
			global::Metro.Debug.Log("GooglePlay: Got authentication result, user is {0}.", new object[] { success ? "authenticated" : "not authenticated" });
			if (success)
			{
				global::Metro.Debug.Log("Successful connection to Google Play.");
				this.hasSyncedCloud = false;
				this.hasSyncedProfile = false;
				this.isAuthenticating = false;
				this.forceStatusCheck = true;
				if (Application.isEditor)
				{
					PlayFabService.Instance.LogInWithDeveloperId();
					return;
				}
			}
			else
			{
				this.isAuthenticating = false;
				this.forceStatusCheck = true;
				global::Metro.Debug.Log("Failed to connect to Google Play.");
			}
		});
	}

	// Token: 0x06001DA7 RID: 7591 RVA: 0x000C8813 File Offset: 0x000C6A13
	private void HandleDisconnection()
	{
		base.LeaderboardState = PlatformLeaderboardState.NotLoggedIn;
		this.hasSyncedCloud = false;
		this.hasSyncedProfile = false;
		GooglePlayAPI.Instance.HandleSignOut();
	}

	// Token: 0x06001DA8 RID: 7592 RVA: 0x000C8834 File Offset: 0x000C6A34
	private void ClearLeaderboardRequests(Leaderboard leaderboard)
	{
		int i = 0;
		while (i < this.requests.Count)
		{
			if (this.requests[i].leaderboard == leaderboard)
			{
				this.requests.RemoveAt(i);
			}
			else
			{
				i++;
			}
		}
	}

	// Token: 0x17000782 RID: 1922
	// (get) Token: 0x06001DA9 RID: 7593 RVA: 0x000C8879 File Offset: 0x000C6A79
	private Leaderboard NextLeaderboard
	{
		get
		{
			if (this.requests.Count == 0)
			{
				return null;
			}
			return this.requests[0].leaderboard;
		}
	}

	// Token: 0x06001DAA RID: 7594 RVA: 0x000C889B File Offset: 0x000C6A9B
	public override bool WriteProfileToCloud(byte[] profileData)
	{
		if (!this.IsAuthenticated || !GooglePlayAPI.Instance.IsCloudReady())
		{
			return false;
		}
		GooglePlayAPI.Instance.WriteFileToCloud(profileData);
		return true;
	}

	// Token: 0x06001DAB RID: 7595 RVA: 0x000C88BF File Offset: 0x000C6ABF
	public override bool ShowLeaderboardUI(Leaderboard leaderboard)
	{
		return GooglePlayAPI.Instance.ShowLeaderboardUI(leaderboard);
	}

	// Token: 0x06001DAC RID: 7596 RVA: 0x000C88CC File Offset: 0x000C6ACC
	public override void ShowAchievementsUI()
	{
		GooglePlayAPI.Instance.ShowAchievementUI(delegate
		{
			Main.Instance.StartCoroutine(this.CheckForDisconnection());
		});
	}

	// Token: 0x06001DAD RID: 7597 RVA: 0x000C88E4 File Offset: 0x000C6AE4
	private IEnumerator CheckForDisconnection()
	{
		yield return new WaitForSeconds(0.4f);
		if (!GooglePlayAPI.Instance.IsAuthenticated())
		{
			this.HandleDisconnection();
		}
		yield break;
	}

	// Token: 0x04001453 RID: 5203
	private bool started;

	// Token: 0x04001454 RID: 5204
	private bool hasSyncedProfile;

	// Token: 0x04001455 RID: 5205
	private bool hasSyncedHighScores;

	// Token: 0x04001456 RID: 5206
	private bool hasSyncedCloud;

	// Token: 0x04001457 RID: 5207
	private bool isAvailable;

	// Token: 0x04001458 RID: 5208
	private bool isPlayFabAvailable;

	// Token: 0x04001459 RID: 5209
	private bool isCloudLoading;

	// Token: 0x0400145A RID: 5210
	private bool canAuthenticate;

	// Token: 0x0400145B RID: 5211
	private bool isAuthenticating;

	// Token: 0x0400145C RID: 5212
	private bool forceStatusCheck;

	// Token: 0x0400145D RID: 5213
	private bool _hasAlreadyPlayed;

	// Token: 0x0400145E RID: 5214
	private bool isRequestModifyingLeaderboard;

	// Token: 0x0400145F RID: 5215
	private static string PlatformId = "play";

	// Token: 0x04001460 RID: 5216
	private List<GooglePlayPlatform.PlatformRequest> requests = new List<GooglePlayPlatform.PlatformRequest>();

	// Token: 0x04001461 RID: 5217
	private GooglePlayPlatform.PlatformRequest currentRequest;

	// Token: 0x04001462 RID: 5218
	private bool isIdleTimerDisabled;

	// Token: 0x04001463 RID: 5219
	private const float PLATFORM_REQUEST_TIMEOUT = 20f;

	// Token: 0x020002A7 RID: 679
	private class PlatformRequest
	{
		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x06001DB2 RID: 7602 RVA: 0x000C89AA File Offset: 0x000C6BAA
		// (set) Token: 0x06001DB3 RID: 7603 RVA: 0x000C89B2 File Offset: 0x000C6BB2
		public bool DidSucceed { get; private set; }

		// Token: 0x06001DB4 RID: 7604 RVA: 0x000C89BC File Offset: 0x000C6BBC
		public bool Start()
		{
			this.requestStartTime = Time.realtimeSinceStartup;
			if (this.leaderboard != null && this.leaderboard.IsDailyChallenge)
			{
				this._isPlayFabRequest = true;
				this._isPlayFabDone = false;
				string[] array = this.leaderboard.Id.Split('_', StringSplitOptions.None);
				if (array.Length == 0)
				{
					return false;
				}
				string text = "daily_" + array[0];
				if (this.type == GooglePlayPlatform.PlatformRequest.Type.UploadScore)
				{
					return PlayFabService.Instance.UpdateStatistic(text, this.score, delegate(bool success)
					{
						this._isPlayFabDone = true;
						this.DidSucceed = success;
					});
				}
				PlayFabService.LeaderboardStart leaderboardStart;
				if (this.type == GooglePlayPlatform.PlatformRequest.Type.DownloadTopScores)
				{
					leaderboardStart = PlayFabService.LeaderboardStart.Top;
				}
				else
				{
					if (this.type != GooglePlayPlatform.PlatformRequest.Type.DownloadSurroundingScores)
					{
						return false;
					}
					leaderboardStart = PlayFabService.LeaderboardStart.PlayerCentered;
				}
				return PlayFabService.Instance.GetLeaderboard(text, leaderboardStart, 11, delegate(List<PlayerLeaderboardEntry> entries)
				{
					if (entries == null)
					{
						this.DidSucceed = false;
					}
					else
					{
						bool flag = false;
						int i = 0;
						while (i < entries.Count)
						{
							PlayerLeaderboardEntry playerLeaderboardEntry = entries[i];
							LeaderboardEntryType leaderboardEntryType = LeaderboardEntryType.GLOBAL;
							if (!(playerLeaderboardEntry.PlayFabId == PlayFabService.Instance.PlayerId))
							{
								goto IL_005F;
							}
							leaderboardEntryType = LeaderboardEntryType.LOCAL;
							if (leaderboardStart != PlayFabService.LeaderboardStart.PlayerCentered || playerLeaderboardEntry.StatValue != 0)
							{
								goto IL_005F;
							}
							global::Metro.Debug.Log("GooglePlay: Ignoring local zero player-centred score.");
							flag = true;
							IL_00B2:
							i++;
							continue;
							IL_005F:
							string text3 = playerLeaderboardEntry.DisplayName;
							if (text3 == null)
							{
								text3 = string.Empty;
							}
							LeaderboardEntry leaderboardEntry = new LeaderboardEntry(text3, leaderboardEntryType, playerLeaderboardEntry.StatValue, (long)(playerLeaderboardEntry.Position + 1 - (flag ? 1 : 0)));
							leaderboardEntry.Id = playerLeaderboardEntry.PlayFabId;
							this.leaderboard.AddEntry(leaderboardEntry);
							goto IL_00B2;
						}
						this.DidSucceed = true;
					}
					this._isPlayFabDone = true;
				});
			}
			else
			{
				switch (this.type)
				{
				case GooglePlayPlatform.PlatformRequest.Type.UploadScore:
					global::Metro.Debug.Log("GooglePlay: Starting score upload request on {0}.", new object[] { this.leaderboard.Id });
					if (GooglePlayAPI.Instance.SetLeaderboardScore(this.leaderboard.Id, this.score, 0, this.leaderboard.DailyChallengeId))
					{
						this._isPlayFabDone = false;
						string text2 = this.leaderboard.Id.ToLower();
						if (!PlayFabService.Instance.UpdateStatistic(text2, this.score, delegate(bool success)
						{
							this._isPlayFabDone = true;
						}))
						{
							global::Metro.Debug.Log("GooglePlay: Failed to upload score {0} to {1} on PlayFab.", new object[] { this.score, text2 });
							this._isPlayFabDone = true;
						}
						return true;
					}
					return false;
				case GooglePlayPlatform.PlatformRequest.Type.DownloadLocalScore:
					global::Metro.Debug.Log("GooglePlay: Starting download local score request on {0}.", new object[] { this.leaderboard.Id });
					this.leaderboard.ClearLocalScore();
					return GooglePlayAPI.Instance.RequestLocalLeaderboardEntry(this.leaderboard.Id, this.leaderboard.IsDailyChallenge);
				case GooglePlayPlatform.PlatformRequest.Type.DownloadTopScores:
					global::Metro.Debug.Log("GooglePlay: Starting download top scores request on {0}.", new object[] { this.leaderboard.Id });
					return GooglePlayAPI.Instance.RequestLeaderboardEntries(this.leaderboard.Id, this.leaderboard.IsDailyChallenge, true, LeaderboardEntryType.GLOBAL);
				case GooglePlayPlatform.PlatformRequest.Type.DownloadFriendScores:
					global::Metro.Debug.Log("GooglePlay: Starting download friend scores request on {0}.", new object[] { this.leaderboard.Id });
					return GooglePlayAPI.Instance.RequestLeaderboardEntries(this.leaderboard.Id, this.leaderboard.IsDailyChallenge, true, LeaderboardEntryType.FRIEND);
				case GooglePlayPlatform.PlatformRequest.Type.DownloadSurroundingScores:
					global::Metro.Debug.Log("GooglePlay: Starting download surrounding scores request on {0}.", new object[] { this.leaderboard.Id });
					return GooglePlayAPI.Instance.RequestLeaderboardEntries(this.leaderboard.Id, this.leaderboard.IsDailyChallenge, false, LeaderboardEntryType.GLOBAL);
				case GooglePlayPlatform.PlatformRequest.Type.SetAchievement:
					global::Metro.Debug.Log("GooglePlay: Starting set achievement request for {0}.", new object[] { this.achievement.Id });
					return GooglePlayAPI.Instance.SetAchievement(this.achievement.Definition.GetIdForPlatform(GooglePlayPlatform.PlatformId));
				default:
					return false;
				}
			}
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06001DB5 RID: 7605 RVA: 0x000C8CC2 File Offset: 0x000C6EC2
		public float Age
		{
			get
			{
				if (this.requestStartTime < 0f)
				{
					return -1f;
				}
				return Time.realtimeSinceStartup - this.requestStartTime;
			}
		}

		// Token: 0x06001DB6 RID: 7606 RVA: 0x000C8CE4 File Offset: 0x000C6EE4
		public bool Finish(float maxRequestTime)
		{
			if (this.type == GooglePlayPlatform.PlatformRequest.Type.SetAchievement)
			{
				if (!GooglePlayAPI.Instance.IsAchievementRequestComplete())
				{
					return false;
				}
				global::Metro.Debug.Log("GooglePlay: Finishing request {0} for achievement {1}.", new object[]
				{
					this.type,
					this.achievement.Id
				});
				this.DidSucceed = true;
				return true;
			}
			else
			{
				if (this._isPlayFabRequest)
				{
					return this._isPlayFabDone;
				}
				if (!GooglePlayAPI.Instance.IsLeaderboardRequestComplete())
				{
					if (this.type == GooglePlayPlatform.PlatformRequest.Type.UploadScore || maxRequestTime <= 0f || this.Age <= maxRequestTime)
					{
						return false;
					}
					GooglePlayAPI.Instance.CancelLeaderboardRequest();
				}
				global::Metro.Debug.Log("GooglePlay: Finishing request {0} for leaderboard {1}.", new object[]
				{
					this.type,
					this.leaderboard.Id
				});
				if (this.type == GooglePlayPlatform.PlatformRequest.Type.UploadScore)
				{
					if (!this._isPlayFabDone)
					{
						return false;
					}
					if (this.scoreUploadFinishTime < 0f)
					{
						this.scoreUploadFinishTime = Time.realtimeSinceStartup;
						global::Metro.Debug.Log("GooglePlay: Waiting for an additional {0}s from {1} before reporting the upload as complete.", new object[] { 1.2f, this.scoreUploadFinishTime });
					}
					float num = Time.realtimeSinceStartup - this.scoreUploadFinishTime;
					if (num < 1.2f)
					{
						global::Metro.Debug.Log("GooglePlay: {0}s to wait ...", new object[] { 1.2f - num });
						return false;
					}
					this.DidSucceed = true;
				}
				else
				{
					int downloadedLeaderboardEntryCount = GooglePlayAPI.Instance.DownloadedLeaderboardEntryCount;
					global::Metro.Debug.Log("GooglePlay: Fetched {0} leaderboard entries.", new object[] { downloadedLeaderboardEntryCount });
					if (downloadedLeaderboardEntryCount < 0)
					{
						this.DidSucceed = false;
						return true;
					}
					LeaderboardEntry downloadedPlayerLeaderboardEntry = GooglePlayAPI.Instance.DownloadedPlayerLeaderboardEntry;
					bool flag = false;
					List<LeaderboardEntry> list = new List<LeaderboardEntry>();
					for (int i = 0; i < downloadedLeaderboardEntryCount; i++)
					{
						LeaderboardEntry downloadedLeaderboardEntry = GooglePlayAPI.Instance.GetDownloadedLeaderboardEntry(i);
						if (this.leaderboard.IsDailyChallenge && (string.IsNullOrEmpty(downloadedLeaderboardEntry.DailyChallengeId) || this.leaderboard.DailyChallengeId != downloadedLeaderboardEntry.DailyChallengeId))
						{
							global::Metro.Debug.LogWarning("Detected leaked score! {0} is for daily challenge id {1}; we're loading scores for {2}. This score will be ignored.", new object[]
							{
								downloadedLeaderboardEntry,
								downloadedLeaderboardEntry.DailyChallengeId,
								this.leaderboard.DailyChallengeId
							});
						}
						else
						{
							flag |= downloadedLeaderboardEntry.Type == LeaderboardEntryType.LOCAL;
							list.Add(downloadedLeaderboardEntry);
						}
					}
					if (this.type == GooglePlayPlatform.PlatformRequest.Type.DownloadTopScores)
					{
						for (int j = 0; j < list.Count; j++)
						{
							list[j].Rank = (long)(j + 1);
						}
						if (!flag && downloadedPlayerLeaderboardEntry != null)
						{
							list.Add(downloadedPlayerLeaderboardEntry);
						}
					}
					else if (this.type == GooglePlayPlatform.PlatformRequest.Type.DownloadSurroundingScores)
					{
						if (list.Count > 0)
						{
							LeaderboardEntry localEntry = this.leaderboard.GetLocalEntry();
							if (localEntry != null && localEntry.Rank > 0L)
							{
								int num2 = this.leaderboard.EntryCount - 1;
								while (num2 >= 0 && this.leaderboard.GetEntry(num2).Rank < 0L)
								{
									num2--;
								}
								LeaderboardEntry leaderboardEntry = ((num2 >= 0) ? this.leaderboard.GetEntry(num2) : localEntry);
								global::Metro.Debug.Log("Found {0} as the lowest-ranked entry in already the leaderboard.", new object[] { leaderboardEntry });
								long num3 = leaderboardEntry.Rank + 1L;
								int k = 0;
								while (k < list.Count)
								{
									LeaderboardEntry leaderboardEntry2 = list[k];
									if (leaderboardEntry2.Score > leaderboardEntry.Score || this.leaderboard.HasScoreFromPlayerId(leaderboardEntry2.Id))
									{
										global::Metro.Debug.Log("Discarding {0} from the new leaderboard entries.", new object[] { leaderboardEntry2 });
										list.RemoveAt(k);
									}
									else
									{
										leaderboardEntry2.Rank = num3;
										num3 += 1L;
										k++;
									}
								}
							}
							else
							{
								long rank = list[0].Rank;
								if (!flag && downloadedPlayerLeaderboardEntry != null)
								{
									int num4 = -1;
									int num5 = -1;
									for (int l = 0; l < list.Count; l++)
									{
										if (num4 == -1 && list[l].Score >= downloadedPlayerLeaderboardEntry.Score)
										{
											num4 = l;
										}
										if (list[l].Score < downloadedPlayerLeaderboardEntry.Score)
										{
											num5 = l;
											break;
										}
									}
									if (num5 == -1)
									{
										num5 = list.Count;
									}
									int num6 = Mathf.Clamp(list.Count / 2, num4, num5);
									list.Insert(num6, downloadedPlayerLeaderboardEntry);
								}
								for (int m = 0; m < list.Count; m++)
								{
									list[m].Rank = rank + (long)m;
								}
							}
						}
					}
					else if (!flag && downloadedPlayerLeaderboardEntry != null)
					{
						list.Add(downloadedPlayerLeaderboardEntry);
					}
					foreach (LeaderboardEntry leaderboardEntry3 in list)
					{
						this.leaderboard.AddEntry(leaderboardEntry3);
					}
					this.DidSucceed = true;
					ulong leaderboardSize = GooglePlayAPI.Instance.GetLeaderboardSize(this.leaderboard.Id);
					this.leaderboard.Count = ((leaderboardSize > 2147483647UL) ? int.MaxValue : ((int)leaderboardSize));
				}
				global::Metro.Debug.Log("GooglePlay: Finished request.");
				return true;
			}
		}

		// Token: 0x06001DB7 RID: 7607 RVA: 0x000C91FC File Offset: 0x000C73FC
		public static GooglePlayPlatform.PlatformRequest AchievementRequest(Achievement achievement)
		{
			return new GooglePlayPlatform.PlatformRequest
			{
				achievement = achievement,
				type = GooglePlayPlatform.PlatformRequest.Type.SetAchievement,
				lowPriority = false
			};
		}

		// Token: 0x06001DB8 RID: 7608 RVA: 0x000C9218 File Offset: 0x000C7418
		public static GooglePlayPlatform.PlatformRequest UploadScoreRequest(Leaderboard leaderboard, int score)
		{
			return new GooglePlayPlatform.PlatformRequest
			{
				leaderboard = leaderboard,
				type = GooglePlayPlatform.PlatformRequest.Type.UploadScore,
				score = score,
				lowPriority = false
			};
		}

		// Token: 0x06001DB9 RID: 7609 RVA: 0x000C923B File Offset: 0x000C743B
		public static GooglePlayPlatform.PlatformRequest DownloadLocalScoreRequest(Leaderboard leaderboard, bool lowPriority = false)
		{
			return new GooglePlayPlatform.PlatformRequest
			{
				leaderboard = leaderboard,
				type = GooglePlayPlatform.PlatformRequest.Type.DownloadLocalScore,
				lowPriority = lowPriority
			};
		}

		// Token: 0x06001DBA RID: 7610 RVA: 0x000C9257 File Offset: 0x000C7457
		public static GooglePlayPlatform.PlatformRequest DownloadTopScoresRequest(Leaderboard leaderboard, bool lowPriority = false)
		{
			return new GooglePlayPlatform.PlatformRequest
			{
				leaderboard = leaderboard,
				type = GooglePlayPlatform.PlatformRequest.Type.DownloadTopScores,
				lowPriority = lowPriority
			};
		}

		// Token: 0x06001DBB RID: 7611 RVA: 0x000C9273 File Offset: 0x000C7473
		public static GooglePlayPlatform.PlatformRequest DownloadFriendScoresRequest(Leaderboard leaderboard, bool lowPriority = false)
		{
			return new GooglePlayPlatform.PlatformRequest
			{
				leaderboard = leaderboard,
				type = GooglePlayPlatform.PlatformRequest.Type.DownloadFriendScores,
				lowPriority = lowPriority
			};
		}

		// Token: 0x06001DBC RID: 7612 RVA: 0x000C928F File Offset: 0x000C748F
		public static GooglePlayPlatform.PlatformRequest DownloadSurroundingScoresRequest(Leaderboard leaderboard, bool lowPriority = false)
		{
			return new GooglePlayPlatform.PlatformRequest
			{
				leaderboard = leaderboard,
				type = GooglePlayPlatform.PlatformRequest.Type.DownloadSurroundingScores,
				lowPriority = lowPriority
			};
		}

		// Token: 0x06001DBD RID: 7613 RVA: 0x000C92AC File Offset: 0x000C74AC
		public override string ToString()
		{
			if (this.type == GooglePlayPlatform.PlatformRequest.Type.SetAchievement)
			{
				return string.Format("[PlatformRequest Type=SetAchievement, Id={0}, Age={1}]", this.achievement.Id, this.Age);
			}
			if (this.type == GooglePlayPlatform.PlatformRequest.Type.UploadScore)
			{
				return string.Format("[PlatformRequest Type=UploadScore, Score={0}, Leaderboard={1}, Age={2}]", this.score, this.leaderboard.Id, this.Age);
			}
			return string.Format("[PlatformRequest Type={0}, Leaderboard={1}, Age={2}]", this.type, this.leaderboard.Id, this.Age);
		}

		// Token: 0x04001464 RID: 5220
		public Achievement achievement;

		// Token: 0x04001465 RID: 5221
		public Leaderboard leaderboard;

		// Token: 0x04001466 RID: 5222
		public GooglePlayPlatform.PlatformRequest.Type type;

		// Token: 0x04001467 RID: 5223
		public int score;

		// Token: 0x04001468 RID: 5224
		public bool lowPriority;

		// Token: 0x04001469 RID: 5225
		private float scoreUploadFinishTime = -1f;

		// Token: 0x0400146A RID: 5226
		private const float UploadDelay = 1.2f;

		// Token: 0x0400146B RID: 5227
		private float requestStartTime = -1f;

		// Token: 0x0400146C RID: 5228
		private bool _isPlayFabRequest;

		// Token: 0x0400146D RID: 5229
		private bool _isPlayFabDone;

		// Token: 0x020002A8 RID: 680
		public enum Type
		{
			// Token: 0x04001470 RID: 5232
			UploadScore,
			// Token: 0x04001471 RID: 5233
			DownloadLocalScore,
			// Token: 0x04001472 RID: 5234
			DownloadTopScores,
			// Token: 0x04001473 RID: 5235
			DownloadFriendScores,
			// Token: 0x04001474 RID: 5236
			DownloadSurroundingScores,
			// Token: 0x04001475 RID: 5237
			SetAchievement
		}
	}
}
