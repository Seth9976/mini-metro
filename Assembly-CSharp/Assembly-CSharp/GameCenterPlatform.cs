using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AOT;
using Metro;
using UI;
using UnityEngine;

// Token: 0x0200029A RID: 666
public class GameCenterPlatform : iOSPlatform
{
	// Token: 0x1700075E RID: 1886
	// (get) Token: 0x06001CFD RID: 7421 RVA: 0x000C64E5 File Offset: 0x000C46E5
	public override Platform.StoreRatingType PlatformStoreRatingType
	{
		get
		{
			if (this.UseAutomaticRatings)
			{
				return Platform.StoreRatingType.AutomaticRating;
			}
			return Platform.StoreRatingType.OptInRating;
		}
	}

	// Token: 0x1700075F RID: 1887
	// (get) Token: 0x06001CFE RID: 7422 RVA: 0x000C64F2 File Offset: 0x000C46F2
	// (set) Token: 0x06001CFF RID: 7423 RVA: 0x000C64FA File Offset: 0x000C46FA
	private bool UseAutomaticRatings { get; set; }

	// Token: 0x06001D00 RID: 7424 RVA: 0x000C6504 File Offset: 0x000C4704
	public override bool Start()
	{
		base.Id = "gamecenter";
		base.HistogramPlatformId = "arcade";
		this.usesRecurringLeaderboards = false;
		this.isArcade = false;
		this.storageService = new PersistentStorageService();
		this.storageService.LoadAll(new Action(this.OniCloudLoadCompleted));
		this.supportsDailyLeaderboards = !this.usesRecurringLeaderboards || GameCenterAPI.SupportsRecurringLeaderboards();
		if (!this.isArcade)
		{
			base.RateURL = "https://itunes.apple.com/app/mini-metro/id837860959?action=write-review";
			base.UpdateRateURL();
		}
		else
		{
			base.RateURL = null;
		}
		IntPtr intPtr = IntPtr.Zero;
		IntPtr zero = IntPtr.Zero;
		intPtr = Marshal.GetFunctionPointerForDelegate<GameCenterAPI.LogDelegate>(new GameCenterAPI.LogDelegate(GameCenterPlatform.OnLog));
		bool flag = this.isArcade;
		this.started = GameCenterAPI.Start(intPtr, zero, flag, this.usesRecurringLeaderboards);
		base.LeaderboardState = (this.started ? PlatformLeaderboardState.WaitingOnInitialization : PlatformLeaderboardState.NotAvailable);
		this.UseAutomaticRatings = !this.isArcade && GameRatingDialogAPI.IsRatingDialogSupported();
		AppleReachability.Instance.ConnectivityChanged += this.OnReachabilityChanged;
		return this.started;
	}

	// Token: 0x17000760 RID: 1888
	// (get) Token: 0x06001D01 RID: 7425 RVA: 0x000C660C File Offset: 0x000C480C
	public override bool CanGameStart
	{
		get
		{
			return this.storageService == null || this.isStorageServiceReady;
		}
	}

	// Token: 0x06001D02 RID: 7426 RVA: 0x000C6620 File Offset: 0x000C4820
	public override void Update()
	{
		base.Update();
		if (!this.started)
		{
			return;
		}
		if (this.storageService != null)
		{
			this.storageService.Update();
		}
		bool flag = GameCenterAPI.CanAuthenticate();
		bool flag2 = GameCenterAPI.IsAuthenticated();
		if (flag != this.canAuthenticate || flag2 != this.isAvailable || this.forceUpdate || (!this.hasAttemptedAuthentication && GameCenterAPI.HasAttemptedAuthentication()))
		{
			global::Metro.Debug.Log("GameCenterPlatform: Updating state, canAuth: {0}, isAvailable: {1}.", new object[] { flag, flag2 });
			this.forceUpdate = false;
			this.hasAttemptedAuthentication = true;
			this.canAuthenticate = flag;
			this.isAvailable = flag2;
			if (this.isAvailable)
			{
				base.LeaderboardState = PlatformLeaderboardState.Available;
			}
			else
			{
				base.LeaderboardState = (this.canAuthenticate ? PlatformLeaderboardState.NotLoggedIn : PlatformLeaderboardState.CannotLogIn);
			}
		}
		if (!this.hasSyncedProfile && GameCenterAPI.AreAchievementsReady())
		{
			base.SyncAchievements();
			this.hasSyncedProfile = true;
		}
		if (!this.hasSyncedHighScores && GameCenterAPI.AreLeaderboardsReady())
		{
			base.SyncHighScores();
			this.hasSyncedHighScores = true;
		}
		if (this.currentRequest != null && this.currentRequest.Finish())
		{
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
			this.currentRequest = null;
		}
		while (this.requests.Count > 0 && this.currentRequest == null && GameCenterAPI.AreAchievementsReady())
		{
			GameCenterPlatform.PlatformRequest platformRequest = this.requests[0];
			this.requests.RemoveAt(0);
			if (platformRequest.Start())
			{
				this.currentRequest = platformRequest;
				this.isRequestModifyingLeaderboard |= this.currentRequest.leaderboard != null && this.currentRequest.type > GameCenterPlatform.PlatformRequest.Type.UploadScore;
			}
			else if (platformRequest.leaderboard != null && this.isRequestModifyingLeaderboard && this.NextLeaderboard != platformRequest.leaderboard)
			{
				this.FinishLeaderboardLoad(platformRequest.leaderboard);
			}
		}
		if (this.screenshots.Count > 0)
		{
			if (ShareAPI.CanShareImage())
			{
				byte[] data = this.screenshots[0].data;
				GCHandle gchandle = GCHandle.Alloc(data, GCHandleType.Pinned);
				ShareAPI.ShareImage(gchandle.AddrOfPinnedObject(), data.Length);
				gchandle.Free();
			}
			this.screenshots.RemoveAt(0);
		}
	}

	// Token: 0x06001D03 RID: 7427 RVA: 0x00004B87 File Offset: 0x00002D87
	public override void Stop()
	{
	}

	// Token: 0x06001D04 RID: 7428 RVA: 0x000C6898 File Offset: 0x000C4A98
	public override void ShowAutomaticRatingDialogIfApplicable()
	{
		if (this.UseAutomaticRatings)
		{
			GameRatingDialogAPI.DisplayRatingDialog();
		}
	}

	// Token: 0x06001D05 RID: 7429 RVA: 0x000C68A8 File Offset: 0x000C4AA8
	public override void AddLoginInterfaceToLeaderboard(Panel leaderboardPanel)
	{
		leaderboardPanel.AddPlatformConnectionWidget(new StringKey(StringId.LEADERBOARD_CONNECT_REQUEST, new Dictionary<StringParameterId, string> { 
		{
			StringParameterId.SERVICE,
			LocaleDatabase.Instance.CurrentLocale.IllativeFormat("Game Center")
		} }), PlatformConnectionStyle.LEADERBOARD, PlatformConnectionCapabilities.CONNECT | PlatformConnectionCapabilities.DISCONNECT).SignalConnectRequest += this.OnConnectionRequest;
	}

	// Token: 0x06001D06 RID: 7430 RVA: 0x000C68F9 File Offset: 0x000C4AF9
	public override bool UploadScore(Leaderboard leaderboard, int score, int dayCount, bool force = false)
	{
		if (!this.IsAuthenticated)
		{
			return false;
		}
		this.AddRequest(GameCenterPlatform.PlatformRequest.UploadScoreRequest(this.usesRecurringLeaderboards, leaderboard, this.idSuffix, score, this.supportsDailyLeaderboards));
		return true;
	}

	// Token: 0x06001D07 RID: 7431 RVA: 0x000C6925 File Offset: 0x000C4B25
	public override bool DownloadScores(Leaderboard leaderboard, bool lowPriority = false)
	{
		return this.IsAuthenticated && this.PopulateLeaderboard(leaderboard, false, lowPriority);
	}

	// Token: 0x06001D08 RID: 7432 RVA: 0x000C693C File Offset: 0x000C4B3C
	public override bool IsLeaderboardDownloading(Leaderboard leaderboard)
	{
		GameCenterPlatform.PlatformRequest platformRequest = this.currentRequest;
		if (((platformRequest != null) ? platformRequest.leaderboard : null) == leaderboard)
		{
			return true;
		}
		using (List<GameCenterPlatform.PlatformRequest>.Enumerator enumerator = this.requests.GetEnumerator())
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

	// Token: 0x06001D09 RID: 7433 RVA: 0x000C69B0 File Offset: 0x000C4BB0
	public override bool CompleteAchievement(Achievement achievement, bool showNotification)
	{
		if (!this.IsAuthenticated)
		{
			return false;
		}
		global::Metro.Debug.Log("GameCenterPlatform: Completing achievement '{0}'.", new object[] { achievement.Id });
		this.AddRequest(GameCenterPlatform.PlatformRequest.AchievementRequest(achievement, this.idSuffix, showNotification));
		return true;
	}

	// Token: 0x06001D0A RID: 7434 RVA: 0x000C69E9 File Offset: 0x000C4BE9
	public override bool IsAchievementCompleted(AchievementDefinition achievement)
	{
		return this.IsAuthenticated && GameCenterAPI.AreAchievementsReady() && GameCenterAPI.GetAchievement(achievement.Id);
	}

	// Token: 0x06001D0B RID: 7435 RVA: 0x000C6A08 File Offset: 0x000C4C08
	public override bool WriteProfileToCloud(byte[] profileData)
	{
		if (this.storageService != null)
		{
			IStorableTypeHandler handlerForType = StorableTypeHandlerRegistry.Instance.GetHandlerForType<ProfileData>();
			if (handlerForType != null)
			{
				string filename = handlerForType.GetFilename(Profile.Instance.PlayerId, Device.Id);
				this.storageService.Store(filename, profileData, delegate(StoreOperationResult result)
				{
				});
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001D0C RID: 7436 RVA: 0x000C6A74 File Offset: 0x000C4C74
	public override bool WriteGameArchiveToCloud(byte[] archiveData)
	{
		if (!this.isArcade)
		{
			return false;
		}
		if (this.storageService != null)
		{
			IStorableTypeHandler handlerForType = StorableTypeHandlerRegistry.Instance.GetHandlerForType<GameArchive>();
			if (handlerForType != null)
			{
				string filename = handlerForType.GetFilename(Profile.Instance.PlayerId, Device.Id);
				this.storageService.Store(filename, archiveData, delegate(StoreOperationResult result)
				{
				});
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001D0D RID: 7437 RVA: 0x000C6AE8 File Offset: 0x000C4CE8
	public override bool DeleteGameArchiveFromCloud(string deviceId)
	{
		if (this.storageService != null)
		{
			IStorableTypeHandler handlerForType = StorableTypeHandlerRegistry.Instance.GetHandlerForType<GameArchive>();
			if (handlerForType != null)
			{
				string filename = handlerForType.GetFilename(Profile.Instance.PlayerId, deviceId);
				return this.storageService.Delete(filename);
			}
		}
		return false;
	}

	// Token: 0x17000761 RID: 1889
	// (get) Token: 0x06001D0E RID: 7438 RVA: 0x000C6B2B File Offset: 0x000C4D2B
	public override bool CanStoreArchivesInCloud
	{
		get
		{
			return this.isArcade;
		}
	}

	// Token: 0x17000762 RID: 1890
	// (get) Token: 0x06001D0F RID: 7439 RVA: 0x000C6B2B File Offset: 0x000C4D2B
	public override bool CanResumeForeignArchives
	{
		get
		{
			return this.isArcade;
		}
	}

	// Token: 0x17000763 RID: 1891
	// (get) Token: 0x06001D10 RID: 7440 RVA: 0x000C6B33 File Offset: 0x000C4D33
	// (set) Token: 0x06001D11 RID: 7441 RVA: 0x000C6B3B File Offset: 0x000C4D3B
	public override bool IsIdleTimerDisabled
	{
		get
		{
			return this.isIdleTimerDisabled;
		}
		set
		{
			this.isIdleTimerDisabled = value;
			PowerAPI.SetIdleTimerDisabled(value);
			global::Metro.Debug.Log("GameCenterPlatform: IsIdleTimerDisabled? {0}", new object[] { value });
		}
	}

	// Token: 0x06001D12 RID: 7442 RVA: 0x000C6B63 File Offset: 0x000C4D63
	private void OnConnectionRequest(PlatformConnectionWidget widget)
	{
		GameCenterAPI.Authenticate();
	}

	// Token: 0x06001D13 RID: 7443 RVA: 0x000C6B6C File Offset: 0x000C4D6C
	private void AddRequest(GameCenterPlatform.PlatformRequest request)
	{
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

	// Token: 0x06001D14 RID: 7444 RVA: 0x000C6BC4 File Offset: 0x000C4DC4
	private bool PopulateLeaderboard(Leaderboard leaderboard, bool force = false, bool lowPriority = false)
	{
		global::Metro.Debug.Log("GameCenterPlatform: PopulateLeaderboard({0}, {1})", new object[] { leaderboard.Id, leaderboard.CityId });
		if (force || leaderboard.NeedsPopulating)
		{
			leaderboard.Clear();
			this.AddRequest(GameCenterPlatform.PlatformRequest.DownloadScoresRequest(this.usesRecurringLeaderboards, leaderboard, this.idSuffix, GameCenterPlatform.PlatformRequest.Type.DownloadTopScores, this.supportsDailyLeaderboards, lowPriority));
			this.AddRequest(GameCenterPlatform.PlatformRequest.DownloadScoresRequest(this.usesRecurringLeaderboards, leaderboard, this.idSuffix, GameCenterPlatform.PlatformRequest.Type.DownloadFriendsScores, this.supportsDailyLeaderboards, lowPriority));
			this.AddRequest(GameCenterPlatform.PlatformRequest.DownloadScoresRequest(this.usesRecurringLeaderboards, leaderboard, this.idSuffix, GameCenterPlatform.PlatformRequest.Type.DownloadSurroundingScores, this.supportsDailyLeaderboards, lowPriority));
		}
		return true;
	}

	// Token: 0x06001D15 RID: 7445 RVA: 0x000C6C68 File Offset: 0x000C4E68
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

	// Token: 0x17000764 RID: 1892
	// (get) Token: 0x06001D16 RID: 7446 RVA: 0x000C6CAD File Offset: 0x000C4EAD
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

	// Token: 0x06001D17 RID: 7447 RVA: 0x000C6CD0 File Offset: 0x000C4ED0
	private void FinishLeaderboardLoad(Leaderboard leaderboard)
	{
		this.isRequestModifyingLeaderboard = false;
		int num = GameCenterAPI.GetLeaderboardEntryCount(leaderboard.Id + this.idSuffix);
		if (num == -1)
		{
			num = 0;
		}
		leaderboard.Count = num;
		leaderboard.OnLoad(true);
		base.SyncPlayerScore(leaderboard, true);
	}

	// Token: 0x17000765 RID: 1893
	// (get) Token: 0x06001D18 RID: 7448 RVA: 0x000C6D18 File Offset: 0x000C4F18
	private bool IsAuthenticated
	{
		get
		{
			return this.started && GameCenterAPI.IsAuthenticated();
		}
	}

	// Token: 0x06001D19 RID: 7449 RVA: 0x000C6D29 File Offset: 0x000C4F29
	public override bool SaveScreenshot(Texture2D screenshot, CityDefinition city, string tag)
	{
		this.screenshots.Add(new GameCenterPlatform.Screenshot(screenshot.EncodeToPNG()));
		return true;
	}

	// Token: 0x17000766 RID: 1894
	// (get) Token: 0x06001D1A RID: 7450 RVA: 0x000C5668 File Offset: 0x000C3868
	public override LocalizedString ScreenshotMessage
	{
		get
		{
			return new LocalizedString(LocaleDatabase.Instance.CurrentLocale, null);
		}
	}

	// Token: 0x06001D1B RID: 7451 RVA: 0x000C6D42 File Offset: 0x000C4F42
	public override bool SaveGIF(byte[] gifData, string tag)
	{
		this.screenshots.Add(new GameCenterPlatform.Screenshot(gifData));
		return true;
	}

	// Token: 0x17000767 RID: 1895
	// (get) Token: 0x06001D1C RID: 7452 RVA: 0x000C6D56 File Offset: 0x000C4F56
	public override bool HasInternetConnection
	{
		get
		{
			return GameCenterPlatform.isReachable;
		}
	}

	// Token: 0x17000768 RID: 1896
	// (get) Token: 0x06001D1D RID: 7453 RVA: 0x000C6D5D File Offset: 0x000C4F5D
	public override bool HasDailyLeaderboard
	{
		get
		{
			return this.supportsDailyLeaderboards;
		}
	}

	// Token: 0x17000769 RID: 1897
	// (get) Token: 0x06001D1E RID: 7454 RVA: 0x000C5668 File Offset: 0x000C3868
	public override LocalizedString GIFMessage
	{
		get
		{
			return new LocalizedString(LocaleDatabase.Instance.CurrentLocale, null);
		}
	}

	// Token: 0x06001D1F RID: 7455 RVA: 0x000C6D65 File Offset: 0x000C4F65
	public override void ShowAchievementsUI()
	{
		GameCenterAPI.ShowAchievementsView();
	}

	// Token: 0x1700076A RID: 1898
	// (get) Token: 0x06001D20 RID: 7456 RVA: 0x0000F230 File Offset: 0x0000D430
	public override bool HasMiniversaryLink
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700076B RID: 1899
	// (get) Token: 0x06001D21 RID: 7457 RVA: 0x000C6D6D File Offset: 0x000C4F6D
	public override StringId MiniversaryCrossPromoStringId
	{
		get
		{
			if (this.isArcade)
			{
				return StringId.EVERGREEN_CROSS_PROMOTION_ARCADE;
			}
			return StringId.EVERGREEN_CROSS_PROMOTION_APP_STORE;
		}
	}

	// Token: 0x06001D22 RID: 7458 RVA: 0x000C6D82 File Offset: 0x000C4F82
	public override void FollowMiniversaryLink()
	{
		if (this.isArcade)
		{
			Application.OpenURL("https://apps.apple.com/us/app/mini-motorways/id1453901000?itsct=arcade_box_details&itscg=30200&at=1010l3a2Q&ct=mini-motorways-metroarcade&app=arcade");
			return;
		}
		Application.OpenURL("https://apple.co/mini-motorways");
	}

	// Token: 0x1700076C RID: 1900
	// (get) Token: 0x06001D23 RID: 7459 RVA: 0x000C6B2B File Offset: 0x000C4D2B
	public override bool SuppressOfflineErrors
	{
		get
		{
			return this.isArcade;
		}
	}

	// Token: 0x06001D24 RID: 7460 RVA: 0x000C6DA1 File Offset: 0x000C4FA1
	[MonoPInvokeCallback(typeof(ReachabilityAPI.LogDelegate))]
	private static void OnLog(string logMessage)
	{
		global::Metro.Debug.Log(logMessage);
	}

	// Token: 0x06001D25 RID: 7461 RVA: 0x000C6DAC File Offset: 0x000C4FAC
	[MonoPInvokeCallback(typeof(ReachabilityAPI.SignalDelegate))]
	private void OnReachabilityChanged(InternetConnectivity newConnectivity)
	{
		GameCenterPlatform.isReachable = newConnectivity == InternetConnectivity.Connected;
		global::Metro.Debug.Log("GameCenterPlatform: OnReachabilityChange({0})", new object[] { newConnectivity });
		if (Platform.Instance is GameCenterPlatform && GameCenterPlatform.isReachable)
		{
			DailyChallenge.Instance.LoadChallenge();
		}
	}

	// Token: 0x06001D26 RID: 7462 RVA: 0x000C6DF8 File Offset: 0x000C4FF8
	private void OniCloudLoadCompleted()
	{
		this.isStorageServiceReady = true;
	}

	// Token: 0x040013FB RID: 5115
	private bool isArcade;

	// Token: 0x040013FC RID: 5116
	private bool usesRecurringLeaderboards;

	// Token: 0x040013FD RID: 5117
	private bool supportsDailyLeaderboards;

	// Token: 0x040013FE RID: 5118
	private string idSuffix = "";

	// Token: 0x040013FF RID: 5119
	private PersistentStorageService storageService;

	// Token: 0x04001400 RID: 5120
	private bool isStorageServiceReady;

	// Token: 0x04001401 RID: 5121
	private bool started;

	// Token: 0x04001402 RID: 5122
	private bool hasSyncedProfile;

	// Token: 0x04001403 RID: 5123
	private bool hasSyncedHighScores;

	// Token: 0x04001404 RID: 5124
	private bool hasAttemptedAuthentication;

	// Token: 0x04001405 RID: 5125
	private bool canAuthenticate;

	// Token: 0x04001406 RID: 5126
	private bool isAvailable;

	// Token: 0x04001407 RID: 5127
	private static bool isReachable = true;

	// Token: 0x04001408 RID: 5128
	private List<GameCenterPlatform.PlatformRequest> requests = new List<GameCenterPlatform.PlatformRequest>();

	// Token: 0x04001409 RID: 5129
	private GameCenterPlatform.PlatformRequest currentRequest;

	// Token: 0x0400140A RID: 5130
	private bool isRequestModifyingLeaderboard;

	// Token: 0x0400140B RID: 5131
	private bool isIdleTimerDisabled;

	// Token: 0x0400140D RID: 5133
	private List<GameCenterPlatform.Screenshot> screenshots = new List<GameCenterPlatform.Screenshot>();

	// Token: 0x0400140E RID: 5134
	private bool forceUpdate;

	// Token: 0x0200029B RID: 667
	private class PlatformRequest
	{
		// Token: 0x06001D29 RID: 7465 RVA: 0x000C6E32 File Offset: 0x000C5032
		private PlatformRequest(bool usesRecurringLeaderboards = false)
		{
			this.usesRecurringLeaderboards = usesRecurringLeaderboards;
		}

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06001D2A RID: 7466 RVA: 0x000C6E4C File Offset: 0x000C504C
		// (set) Token: 0x06001D2B RID: 7467 RVA: 0x000C6E54 File Offset: 0x000C5054
		public bool DidSucceed { get; private set; }

		// Token: 0x06001D2C RID: 7468 RVA: 0x000C6E60 File Offset: 0x000C5060
		public bool Start()
		{
			string text = "";
			if (this.leaderboard != null)
			{
				global::Metro.Debug.Log("GameCenterPlatform: Starting leaderboard request {0} on {1}.", new object[]
				{
					this.type,
					this.leaderboard.Id
				});
				if (!this.supportsDailyChallenge && this.leaderboard.IsDailyChallenge)
				{
					global::Metro.Debug.Log("GameCenterPlatform: Skipping because we don't support daily leaderboards.");
					return true;
				}
				text = this.leaderboard.Id;
				if (!string.IsNullOrEmpty(this.idSuffix))
				{
					if (this.usesRecurringLeaderboards && this.leaderboard.IsDailyChallenge)
					{
						text = text.Split(new char[] { '_' })[0];
					}
					text += this.idSuffix;
				}
			}
			switch (this.type)
			{
			case GameCenterPlatform.PlatformRequest.Type.UploadScore:
			{
				int num = 0;
				if (this.leaderboard.IsDailyChallenge)
				{
					num = this.leaderboard.DailyChallengeIntegerId;
				}
				return GameCenterAPI.SetLeaderboardScore(text, this.score, num);
			}
			case GameCenterPlatform.PlatformRequest.Type.DownloadTopScores:
				return GameCenterAPI.RequestTopLeaderboardEntries(text, this.leaderboard.IsDailyChallenge);
			case GameCenterPlatform.PlatformRequest.Type.DownloadFriendsScores:
				return GameCenterAPI.RequestFriendsLeaderboardEntries(text, this.leaderboard.IsDailyChallenge);
			case GameCenterPlatform.PlatformRequest.Type.DownloadSurroundingScores:
			{
				string text2 = text;
				LeaderboardEntry localEntry = this.leaderboard.GetLocalEntry();
				return GameCenterAPI.RequestSurroundingLeaderboardEntries(text2, (localEntry != null) ? localEntry.Rank : (-1L), this.leaderboard.IsDailyChallenge);
			}
			case GameCenterPlatform.PlatformRequest.Type.SetAchievement:
				return GameCenterAPI.SetAchievement(this.achievement.Id + this.idSuffix, this.showBanner);
			default:
				return false;
			}
		}

		// Token: 0x06001D2D RID: 7469 RVA: 0x000C6FDC File Offset: 0x000C51DC
		public bool Finish()
		{
			if (this.type == GameCenterPlatform.PlatformRequest.Type.SetAchievement)
			{
				if (!GameCenterAPI.IsAchievementRequestFinished())
				{
					return false;
				}
				this.DidSucceed = true;
				return true;
			}
			else
			{
				if (!this.supportsDailyChallenge && this.leaderboard.IsDailyChallenge)
				{
					this.DidSucceed = true;
					return true;
				}
				if (!GameCenterAPI.IsLeaderboardRequestFinished())
				{
					return false;
				}
				if (this.type == GameCenterPlatform.PlatformRequest.Type.UploadScore)
				{
					if (this.scoreUploadFinishTime < 0f)
					{
						this.scoreUploadFinishTime = Time.realtimeSinceStartup;
					}
					if (Time.realtimeSinceStartup - this.scoreUploadFinishTime < 1.5f)
					{
						return false;
					}
					this.DidSucceed = true;
				}
				else
				{
					int retrievedLeaderboardEntryCount = GameCenterAPI.GetRetrievedLeaderboardEntryCount();
					if (retrievedLeaderboardEntryCount < 0)
					{
						this.DidSucceed = false;
						return true;
					}
					this.DidSucceed = true;
					for (int i = 0; i < retrievedLeaderboardEntryCount; i++)
					{
						IntPtr zero = IntPtr.Zero;
						IntPtr zero2 = IntPtr.Zero;
						int num = 0;
						int num2 = 0;
						long num3 = 0L;
						bool flag;
						bool flag2;
						if (GameCenterAPI.GetRetrievedLeaderboardEntry(i, ref zero, ref zero2, ref num2, ref num3, ref num, out flag, out flag2))
						{
							string text = Marshal.PtrToStringAuto(zero);
							string text2 = Marshal.PtrToStringAuto(zero2);
							string text3 = "";
							foreach (int num4 in text2)
							{
								if (num4 != 8236 && num4 != 8234 && num4 != 8235 && num4 != 8206 && num4 != 8207)
								{
									text3 += ((char)num4).ToString();
								}
							}
							text2 = text3;
							LeaderboardEntryType leaderboardEntryType = LeaderboardEntryType.GLOBAL;
							if (flag)
							{
								leaderboardEntryType = LeaderboardEntryType.LOCAL;
							}
							else if (flag2)
							{
								leaderboardEntryType = LeaderboardEntryType.FRIEND;
							}
							if (string.IsNullOrEmpty(this.idSuffix) && flag && this.leaderboard.IsDailyChallenge && num != this.leaderboard.DailyChallengeIntegerId)
							{
								global::Metro.Debug.Log("GameCenterPlatform: Ignoring local score for daily challenge {0}, as it was submitted for daily challenge {1}.", new object[]
								{
									this.leaderboard.DailyChallengeIntegerId,
									num
								});
							}
							else
							{
								LeaderboardEntry leaderboardEntry = new LeaderboardEntry(text2, leaderboardEntryType, num2, num3);
								leaderboardEntry.Id = text;
								this.leaderboard.AddEntry(leaderboardEntry);
							}
						}
					}
				}
				return true;
			}
		}

		// Token: 0x06001D2E RID: 7470 RVA: 0x000C71DA File Offset: 0x000C53DA
		public static GameCenterPlatform.PlatformRequest AchievementRequest(Achievement achievement, string idSuffix, bool showNotification)
		{
			return new GameCenterPlatform.PlatformRequest(false)
			{
				idSuffix = idSuffix,
				achievement = achievement,
				showBanner = showNotification,
				type = GameCenterPlatform.PlatformRequest.Type.SetAchievement,
				lowPriority = false
			};
		}

		// Token: 0x06001D2F RID: 7471 RVA: 0x000C7205 File Offset: 0x000C5405
		public static GameCenterPlatform.PlatformRequest UploadScoreRequest(bool usesRecurringLeaderboards, Leaderboard leaderboard, string idSuffix, int score, bool supportsDailyChallenge)
		{
			return new GameCenterPlatform.PlatformRequest(usesRecurringLeaderboards)
			{
				idSuffix = idSuffix,
				leaderboard = leaderboard,
				type = GameCenterPlatform.PlatformRequest.Type.UploadScore,
				supportsDailyChallenge = supportsDailyChallenge,
				score = score,
				lowPriority = false
			};
		}

		// Token: 0x06001D30 RID: 7472 RVA: 0x000C7238 File Offset: 0x000C5438
		public static GameCenterPlatform.PlatformRequest DownloadScoresRequest(bool usesRecurringLeaderboards, Leaderboard leaderboard, string idSuffix, GameCenterPlatform.PlatformRequest.Type requestType, bool supportsDailyChallenge, bool lowPriority = false)
		{
			return new GameCenterPlatform.PlatformRequest(usesRecurringLeaderboards)
			{
				idSuffix = idSuffix,
				leaderboard = leaderboard,
				type = requestType,
				supportsDailyChallenge = supportsDailyChallenge,
				lowPriority = lowPriority
			};
		}

		// Token: 0x0400140F RID: 5135
		public Achievement achievement;

		// Token: 0x04001410 RID: 5136
		public Leaderboard leaderboard;

		// Token: 0x04001411 RID: 5137
		public bool usesRecurringLeaderboards;

		// Token: 0x04001412 RID: 5138
		public string idSuffix;

		// Token: 0x04001413 RID: 5139
		public GameCenterPlatform.PlatformRequest.Type type;

		// Token: 0x04001414 RID: 5140
		public bool showBanner;

		// Token: 0x04001415 RID: 5141
		public int score;

		// Token: 0x04001416 RID: 5142
		public bool supportsDailyChallenge;

		// Token: 0x04001417 RID: 5143
		public bool lowPriority;

		// Token: 0x04001418 RID: 5144
		private float scoreUploadFinishTime = -1f;

		// Token: 0x04001419 RID: 5145
		private const float UploadDelay = 1.5f;

		// Token: 0x0200029C RID: 668
		public enum Type
		{
			// Token: 0x0400141C RID: 5148
			UploadScore,
			// Token: 0x0400141D RID: 5149
			DownloadTopScores,
			// Token: 0x0400141E RID: 5150
			DownloadFriendsScores,
			// Token: 0x0400141F RID: 5151
			DownloadSurroundingScores,
			// Token: 0x04001420 RID: 5152
			SetAchievement
		}
	}

	// Token: 0x0200029D RID: 669
	private struct Screenshot
	{
		// Token: 0x06001D31 RID: 7473 RVA: 0x000C7265 File Offset: 0x000C5465
		public Screenshot(byte[] data)
		{
			this.data = data;
		}

		// Token: 0x04001421 RID: 5153
		public byte[] data;
	}
}
