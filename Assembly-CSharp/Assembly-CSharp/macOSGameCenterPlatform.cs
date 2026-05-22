using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AOT;
using Metro;
using UI;
using UnityEngine;

// Token: 0x020002D7 RID: 727
public class macOSGameCenterPlatform : Platform
{
	// Token: 0x1700079C RID: 1948
	// (get) Token: 0x06001EB3 RID: 7859 RVA: 0x000CCC1F File Offset: 0x000CAE1F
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

	// Token: 0x06001EB4 RID: 7860 RVA: 0x000CCC2C File Offset: 0x000CAE2C
	public override bool Start()
	{
		base.Id = "gamecenter";
		base.HistogramPlatformId = "arcade";
		if (this.isArcade)
		{
			this.storageService = new PersistentStorageService();
			this.storageService.LoadAll(new Action(this.OniCloudLoadCompleted));
			if (!Application.isEditor)
			{
				try
				{
					macOSGameCenterPlatform.InitializeFairPlay();
				}
				catch (Exception ex)
				{
					global::Metro.Debug.Log("Failed to run the FairPlay check.\n{0}", new object[] { ex });
					Main.Instance.Exit();
				}
			}
		}
		this.supportsDailyLeaderboards = !this.isArcade || GameCenterAPI.SupportsRecurringLeaderboards();
		base.RateURL = null;
		IntPtr intPtr = IntPtr.Zero;
		IntPtr zero = IntPtr.Zero;
		intPtr = Marshal.GetFunctionPointerForDelegate<GameCenterAPI.LogDelegate>(new GameCenterAPI.LogDelegate(macOSGameCenterPlatform.OnLog));
		bool flag = this.isArcade;
		this.started = GameCenterAPI.Start(intPtr, zero, flag, this.isArcade);
		base.LeaderboardState = (this.started ? PlatformLeaderboardState.WaitingOnInitialization : PlatformLeaderboardState.NotAvailable);
		this.UseAutomaticRatings = false;
		AppleReachability.Instance.ConnectivityChanged += this.OnReachabilityChanged;
		return this.started;
	}

	// Token: 0x1700079D RID: 1949
	// (get) Token: 0x06001EB5 RID: 7861 RVA: 0x000CCD44 File Offset: 0x000CAF44
	public override bool CanGameStart
	{
		get
		{
			return this.storageService == null || this.isStorageServiceReady;
		}
	}

	// Token: 0x06001EB6 RID: 7862 RVA: 0x00003D18 File Offset: 0x00001F18
	public override bool SupportsUgc()
	{
		return false;
	}

	// Token: 0x06001EB7 RID: 7863 RVA: 0x000CCD58 File Offset: 0x000CAF58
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
			global::Metro.Debug.Log("GameCenterPlatform: Current request is finishing.");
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
		while (this.requests.Count > 0 && this.currentRequest == null && GameCenterAPI.AreAchievementsReady() && GameCenterAPI.AreLeaderboardsReady())
		{
			macOSGameCenterPlatform.PlatformRequest platformRequest = this.requests[0];
			this.requests.RemoveAt(0);
			if (platformRequest.Start())
			{
				this.currentRequest = platformRequest;
				this.isRequestModifyingLeaderboard |= this.currentRequest.leaderboard != null && this.currentRequest.type > macOSGameCenterPlatform.PlatformRequest.Type.UploadScore;
			}
			else if (platformRequest.leaderboard != null && this.isRequestModifyingLeaderboard && this.NextLeaderboard != platformRequest.leaderboard)
			{
				this.FinishLeaderboardLoad(platformRequest.leaderboard);
			}
		}
	}

	// Token: 0x06001EB8 RID: 7864 RVA: 0x00004B87 File Offset: 0x00002D87
	public override void Stop()
	{
	}

	// Token: 0x06001EB9 RID: 7865 RVA: 0x00004B87 File Offset: 0x00002D87
	public override void AddInterfaceToOptionsScreen(Panel optionsPanel)
	{
	}

	// Token: 0x06001EBA RID: 7866 RVA: 0x000CCF8C File Offset: 0x000CB18C
	public override void AddLoginInterfaceToLeaderboard(Panel leaderboardPanel)
	{
		leaderboardPanel.AddPlatformConnectionWidget(new StringKey(StringId.LEADERBOARD_CONNECT_REQUEST, new Dictionary<StringParameterId, string> { 
		{
			StringParameterId.SERVICE,
			LocaleDatabase.Instance.CurrentLocale.IllativeFormat("Game Center")
		} }), PlatformConnectionStyle.LEADERBOARD, PlatformConnectionCapabilities.CONNECT | PlatformConnectionCapabilities.DISCONNECT).SignalConnectRequest += this.OnConnectionRequest;
	}

	// Token: 0x06001EBB RID: 7867 RVA: 0x000CCFDD File Offset: 0x000CB1DD
	public override bool UploadScore(Leaderboard leaderboard, int score, int dayCount, bool force = false)
	{
		if (!this.IsAuthenticated)
		{
			return false;
		}
		this.AddRequest(macOSGameCenterPlatform.PlatformRequest.UploadScoreRequest(leaderboard, this.idSuffix, score, this.supportsDailyLeaderboards));
		return true;
	}

	// Token: 0x06001EBC RID: 7868 RVA: 0x000CD003 File Offset: 0x000CB203
	public override bool DownloadScores(Leaderboard leaderboard, bool lowPriority = false)
	{
		return this.IsAuthenticated && this.PopulateLeaderboard(leaderboard, false, lowPriority);
	}

	// Token: 0x06001EBD RID: 7869 RVA: 0x000CD018 File Offset: 0x000CB218
	public override bool IsLeaderboardDownloading(Leaderboard leaderboard)
	{
		macOSGameCenterPlatform.PlatformRequest platformRequest = this.currentRequest;
		if (((platformRequest != null) ? platformRequest.leaderboard : null) == leaderboard)
		{
			return true;
		}
		using (List<macOSGameCenterPlatform.PlatformRequest>.Enumerator enumerator = this.requests.GetEnumerator())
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

	// Token: 0x06001EBE RID: 7870 RVA: 0x000CD08C File Offset: 0x000CB28C
	public override bool CompleteAchievement(Achievement achievement, bool showNotification)
	{
		if (!this.IsAuthenticated)
		{
			return false;
		}
		global::Metro.Debug.Log("GameCenterPlatform: Completing achievement '{0}'.", new object[] { achievement.Id });
		this.AddRequest(macOSGameCenterPlatform.PlatformRequest.AchievementRequest(achievement, this.idSuffix, showNotification));
		return true;
	}

	// Token: 0x06001EBF RID: 7871 RVA: 0x000CD0C5 File Offset: 0x000CB2C5
	public override bool IsAchievementCompleted(AchievementDefinition achievement)
	{
		return this.IsAuthenticated && GameCenterAPI.AreAchievementsReady() && GameCenterAPI.GetAchievement(achievement.Id);
	}

	// Token: 0x06001EC0 RID: 7872 RVA: 0x000CD0E4 File Offset: 0x000CB2E4
	public override bool WriteProfileToCloud(byte[] profileData)
	{
		bool flag = false;
		if (this.storageService != null)
		{
			IStorableTypeHandler handlerForType = StorableTypeHandlerRegistry.Instance.GetHandlerForType<ProfileData>();
			if (handlerForType != null)
			{
				string profileFilename = handlerForType.GetFilename(Profile.Instance.PlayerId, Device.Id);
				this.filesBeingWritten.Add(profileFilename);
				this.storageService.Store(profileFilename, profileData, delegate(StoreOperationResult result)
				{
					this.filesBeingWritten.Remove(profileFilename);
				});
			}
		}
		return flag;
	}

	// Token: 0x1700079E RID: 1950
	// (get) Token: 0x06001EC1 RID: 7873 RVA: 0x000CD164 File Offset: 0x000CB364
	public override bool CanStop
	{
		get
		{
			if (this.filesBeingWritten.Count == 0)
			{
				return true;
			}
			foreach (string text in this.filesBeingWritten)
			{
				global::Metro.Debug.Log("Waiting for {0} to finish writing to iCloud before exit.", new object[] { text });
			}
			return false;
		}
	}

	// Token: 0x06001EC2 RID: 7874 RVA: 0x000CD1D4 File Offset: 0x000CB3D4
	public override bool WriteGameArchiveToCloud(byte[] archiveData)
	{
		if (this.storageService != null)
		{
			IStorableTypeHandler handlerForType = StorableTypeHandlerRegistry.Instance.GetHandlerForType<GameArchive>();
			if (handlerForType != null)
			{
				string archiveFilename = handlerForType.GetFilename(Profile.Instance.PlayerId, Device.Id);
				this.filesBeingWritten.Add(archiveFilename);
				this.storageService.Store(archiveFilename, archiveData, delegate(StoreOperationResult result)
				{
					this.filesBeingWritten.Remove(archiveFilename);
				});
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001EC3 RID: 7875 RVA: 0x000CD254 File Offset: 0x000CB454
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

	// Token: 0x1700079F RID: 1951
	// (get) Token: 0x06001EC4 RID: 7876 RVA: 0x000CD297 File Offset: 0x000CB497
	public override bool CanStoreArchivesInCloud
	{
		get
		{
			return this.isArcade;
		}
	}

	// Token: 0x170007A0 RID: 1952
	// (get) Token: 0x06001EC5 RID: 7877 RVA: 0x000CD297 File Offset: 0x000CB497
	public override bool CanResumeForeignArchives
	{
		get
		{
			return this.isArcade;
		}
	}

	// Token: 0x170007A1 RID: 1953
	// (get) Token: 0x06001EC6 RID: 7878 RVA: 0x00003D18 File Offset: 0x00001F18
	public override bool IsIdleTimerDisabled
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06001EC7 RID: 7879 RVA: 0x000CD29F File Offset: 0x000CB49F
	public override void FollowMiniversaryLink()
	{
		Application.OpenURL("https://apps.apple.com/us/app/mini-motorways/id1453901000?itsct=arcade_box_details&itscg=30200&at=1010l3a2Q&ct=mini-motorways-metroarcade&app=arcade");
	}

	// Token: 0x170007A2 RID: 1954
	// (get) Token: 0x06001EC8 RID: 7880 RVA: 0x0000F230 File Offset: 0x0000D430
	public override bool HasMiniversaryLink
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170007A3 RID: 1955
	// (get) Token: 0x06001EC9 RID: 7881 RVA: 0x000CD2AB File Offset: 0x000CB4AB
	public override StringId MiniversaryCrossPromoStringId
	{
		get
		{
			return StringId.EVERGREEN_CROSS_PROMOTION_ARCADE;
		}
	}

	// Token: 0x170007A4 RID: 1956
	// (get) Token: 0x06001ECA RID: 7882 RVA: 0x000CD2B2 File Offset: 0x000CB4B2
	// (set) Token: 0x06001ECB RID: 7883 RVA: 0x000CD2BA File Offset: 0x000CB4BA
	private bool UseAutomaticRatings { get; set; }

	// Token: 0x06001ECC RID: 7884 RVA: 0x000C6B63 File Offset: 0x000C4D63
	private void OnConnectionRequest(PlatformConnectionWidget widget)
	{
		GameCenterAPI.Authenticate();
	}

	// Token: 0x06001ECD RID: 7885 RVA: 0x000CD2C4 File Offset: 0x000CB4C4
	private void AddRequest(macOSGameCenterPlatform.PlatformRequest request)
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

	// Token: 0x06001ECE RID: 7886 RVA: 0x000CD31C File Offset: 0x000CB51C
	private bool PopulateLeaderboard(Leaderboard leaderboard, bool force = false, bool lowPriority = false)
	{
		global::Metro.Debug.Log("GameCenterPlatform: PopulateLeaderboard({0}, {1})", new object[] { leaderboard.Id, leaderboard.CityId });
		if (force || leaderboard.NeedsPopulating)
		{
			leaderboard.Clear();
			this.AddRequest(macOSGameCenterPlatform.PlatformRequest.DownloadScoresRequest(leaderboard, this.idSuffix, macOSGameCenterPlatform.PlatformRequest.Type.DownloadTopScores, this.supportsDailyLeaderboards, lowPriority));
			this.AddRequest(macOSGameCenterPlatform.PlatformRequest.DownloadScoresRequest(leaderboard, this.idSuffix, macOSGameCenterPlatform.PlatformRequest.Type.DownloadFriendsScores, this.supportsDailyLeaderboards, lowPriority));
			this.AddRequest(macOSGameCenterPlatform.PlatformRequest.DownloadScoresRequest(leaderboard, this.idSuffix, macOSGameCenterPlatform.PlatformRequest.Type.DownloadSurroundingScores, this.supportsDailyLeaderboards, lowPriority));
		}
		return true;
	}

	// Token: 0x06001ECF RID: 7887 RVA: 0x000CD3AC File Offset: 0x000CB5AC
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

	// Token: 0x170007A5 RID: 1957
	// (get) Token: 0x06001ED0 RID: 7888 RVA: 0x000CD3F1 File Offset: 0x000CB5F1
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

	// Token: 0x06001ED1 RID: 7889 RVA: 0x000CD414 File Offset: 0x000CB614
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
		base.SyncPlayerScore(leaderboard, false);
	}

	// Token: 0x170007A6 RID: 1958
	// (get) Token: 0x06001ED2 RID: 7890 RVA: 0x000CD45C File Offset: 0x000CB65C
	private bool IsAuthenticated
	{
		get
		{
			return this.started && GameCenterAPI.IsAuthenticated();
		}
	}

	// Token: 0x170007A7 RID: 1959
	// (get) Token: 0x06001ED3 RID: 7891 RVA: 0x000CCBE1 File Offset: 0x000CADE1
	public override LocalizedString ScreenshotMessage
	{
		get
		{
			return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.SCREENSHOT_SAVED_TO_PICTURES);
		}
	}

	// Token: 0x170007A8 RID: 1960
	// (get) Token: 0x06001ED4 RID: 7892 RVA: 0x000CD46D File Offset: 0x000CB66D
	public override bool HasInternetConnection
	{
		get
		{
			return macOSGameCenterPlatform.isReachable;
		}
	}

	// Token: 0x170007A9 RID: 1961
	// (get) Token: 0x06001ED5 RID: 7893 RVA: 0x000CD474 File Offset: 0x000CB674
	public override bool HasDailyLeaderboard
	{
		get
		{
			return this.supportsDailyLeaderboards;
		}
	}

	// Token: 0x170007AA RID: 1962
	// (get) Token: 0x06001ED6 RID: 7894 RVA: 0x0000F230 File Offset: 0x0000D430
	public override bool HasGameCenterChallenges
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170007AB RID: 1963
	// (get) Token: 0x06001ED7 RID: 7895 RVA: 0x000CCBFC File Offset: 0x000CADFC
	public override LocalizedString GIFMessage
	{
		get
		{
			return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.ANIMATED_GIF_SAVED_TO_PICTURES);
		}
	}

	// Token: 0x06001ED8 RID: 7896 RVA: 0x000C6D65 File Offset: 0x000C4F65
	public override void ShowAchievementsUI()
	{
		GameCenterAPI.ShowAchievementsView();
	}

	// Token: 0x170007AC RID: 1964
	// (get) Token: 0x06001ED9 RID: 7897 RVA: 0x000CD297 File Offset: 0x000CB497
	public override bool SuppressOfflineErrors
	{
		get
		{
			return this.isArcade;
		}
	}

	// Token: 0x06001EDA RID: 7898 RVA: 0x000C6DA1 File Offset: 0x000C4FA1
	[MonoPInvokeCallback(typeof(Action<string>))]
	private static void OnLog(string logMessage)
	{
		global::Metro.Debug.Log(logMessage);
	}

	// Token: 0x06001EDB RID: 7899 RVA: 0x000CD47C File Offset: 0x000CB67C
	[MonoPInvokeCallback(typeof(Action<InternetConnectivity>))]
	private void OnReachabilityChanged(InternetConnectivity newConnectivity)
	{
		macOSGameCenterPlatform.isReachable = newConnectivity == InternetConnectivity.Connected;
		global::Metro.Debug.Log("GameCenterPlatform: OnReachabilityChange({0})", new object[] { newConnectivity });
		if (macOSGameCenterPlatform.isReachable)
		{
			DailyChallenge.Instance.LoadChallenge();
		}
	}

	// Token: 0x06001EDC RID: 7900 RVA: 0x000CD4B1 File Offset: 0x000CB6B1
	private void OniCloudLoadCompleted()
	{
		this.isStorageServiceReady = true;
	}

	// Token: 0x06001EDD RID: 7901 RVA: 0x00004B87 File Offset: 0x00002D87
	private static void InitializeFairPlay()
	{
	}

	// Token: 0x040014EE RID: 5358
	private bool isArcade;

	// Token: 0x040014EF RID: 5359
	private bool supportsDailyLeaderboards;

	// Token: 0x040014F0 RID: 5360
	private string idSuffix = "";

	// Token: 0x040014F1 RID: 5361
	private PersistentStorageService storageService;

	// Token: 0x040014F2 RID: 5362
	private bool isStorageServiceReady;

	// Token: 0x040014F3 RID: 5363
	private bool started;

	// Token: 0x040014F4 RID: 5364
	private bool hasSyncedProfile;

	// Token: 0x040014F5 RID: 5365
	private bool hasSyncedHighScores;

	// Token: 0x040014F6 RID: 5366
	private bool hasAttemptedAuthentication;

	// Token: 0x040014F7 RID: 5367
	private bool canAuthenticate;

	// Token: 0x040014F8 RID: 5368
	private bool isAvailable;

	// Token: 0x040014F9 RID: 5369
	private static bool isReachable = true;

	// Token: 0x040014FA RID: 5370
	private List<macOSGameCenterPlatform.PlatformRequest> requests = new List<macOSGameCenterPlatform.PlatformRequest>();

	// Token: 0x040014FB RID: 5371
	private macOSGameCenterPlatform.PlatformRequest currentRequest;

	// Token: 0x040014FC RID: 5372
	private bool isRequestModifyingLeaderboard;

	// Token: 0x040014FD RID: 5373
	private HashSet<string> filesBeingWritten = new HashSet<string>();

	// Token: 0x040014FE RID: 5374
	private bool forceUpdate;

	// Token: 0x020002D8 RID: 728
	private class PlatformRequest
	{
		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06001EE0 RID: 7904 RVA: 0x000CD4EB File Offset: 0x000CB6EB
		// (set) Token: 0x06001EE1 RID: 7905 RVA: 0x000CD4F3 File Offset: 0x000CB6F3
		public bool DidSucceed { get; private set; }

		// Token: 0x06001EE2 RID: 7906 RVA: 0x000CD4FC File Offset: 0x000CB6FC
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
					if (this.leaderboard.IsDailyChallenge)
					{
						text = text.Split(new char[] { '_' })[0];
					}
					text += this.idSuffix;
				}
			}
			switch (this.type)
			{
			case macOSGameCenterPlatform.PlatformRequest.Type.UploadScore:
			{
				int num = 0;
				if (this.leaderboard.IsDailyChallenge)
				{
					num = this.leaderboard.DailyChallengeIntegerId;
				}
				return GameCenterAPI.SetLeaderboardScore(text, this.score, num);
			}
			case macOSGameCenterPlatform.PlatformRequest.Type.DownloadTopScores:
				return GameCenterAPI.RequestTopLeaderboardEntries(text, this.leaderboard.IsDailyChallenge);
			case macOSGameCenterPlatform.PlatformRequest.Type.DownloadFriendsScores:
				return GameCenterAPI.RequestFriendsLeaderboardEntries(text, this.leaderboard.IsDailyChallenge);
			case macOSGameCenterPlatform.PlatformRequest.Type.DownloadSurroundingScores:
			{
				string text2 = text;
				LeaderboardEntry localEntry = this.leaderboard.GetLocalEntry();
				return GameCenterAPI.RequestSurroundingLeaderboardEntries(text2, (localEntry != null) ? localEntry.Rank : (-1L), this.leaderboard.IsDailyChallenge);
			}
			case macOSGameCenterPlatform.PlatformRequest.Type.SetAchievement:
				return GameCenterAPI.SetAchievement(this.achievement.Id + this.idSuffix, this.showBanner);
			default:
				return false;
			}
		}

		// Token: 0x06001EE3 RID: 7907 RVA: 0x000CD670 File Offset: 0x000CB870
		public bool Finish()
		{
			if (this.type == macOSGameCenterPlatform.PlatformRequest.Type.SetAchievement)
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
				if (this.type == macOSGameCenterPlatform.PlatformRequest.Type.UploadScore)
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

		// Token: 0x06001EE4 RID: 7908 RVA: 0x000CD86E File Offset: 0x000CBA6E
		public static macOSGameCenterPlatform.PlatformRequest AchievementRequest(Achievement achievement, string idSuffix, bool showNotification)
		{
			return new macOSGameCenterPlatform.PlatformRequest
			{
				achievement = achievement,
				idSuffix = idSuffix,
				showBanner = showNotification,
				type = macOSGameCenterPlatform.PlatformRequest.Type.SetAchievement,
				lowPriority = false
			};
		}

		// Token: 0x06001EE5 RID: 7909 RVA: 0x000CD898 File Offset: 0x000CBA98
		public static macOSGameCenterPlatform.PlatformRequest UploadScoreRequest(Leaderboard leaderboard, string idSuffix, int score, bool supportsDailyChallenge)
		{
			return new macOSGameCenterPlatform.PlatformRequest
			{
				leaderboard = leaderboard,
				idSuffix = idSuffix,
				type = macOSGameCenterPlatform.PlatformRequest.Type.UploadScore,
				supportsDailyChallenge = supportsDailyChallenge,
				score = score,
				lowPriority = false
			};
		}

		// Token: 0x06001EE6 RID: 7910 RVA: 0x000CD8C9 File Offset: 0x000CBAC9
		public static macOSGameCenterPlatform.PlatformRequest DownloadScoresRequest(Leaderboard leaderboard, string idSuffix, macOSGameCenterPlatform.PlatformRequest.Type requestType, bool supportsDailyChallenge, bool lowPriority = false)
		{
			return new macOSGameCenterPlatform.PlatformRequest
			{
				leaderboard = leaderboard,
				idSuffix = idSuffix,
				type = requestType,
				supportsDailyChallenge = supportsDailyChallenge,
				lowPriority = lowPriority
			};
		}

		// Token: 0x04001500 RID: 5376
		public Achievement achievement;

		// Token: 0x04001501 RID: 5377
		public Leaderboard leaderboard;

		// Token: 0x04001502 RID: 5378
		public string idSuffix;

		// Token: 0x04001503 RID: 5379
		public macOSGameCenterPlatform.PlatformRequest.Type type;

		// Token: 0x04001504 RID: 5380
		public bool showBanner;

		// Token: 0x04001505 RID: 5381
		public int score;

		// Token: 0x04001506 RID: 5382
		public bool supportsDailyChallenge;

		// Token: 0x04001507 RID: 5383
		public bool lowPriority;

		// Token: 0x04001508 RID: 5384
		private float scoreUploadFinishTime = -1f;

		// Token: 0x04001509 RID: 5385
		private const float UploadDelay = 1.5f;

		// Token: 0x020002D9 RID: 729
		public enum Type
		{
			// Token: 0x0400150C RID: 5388
			UploadScore,
			// Token: 0x0400150D RID: 5389
			DownloadTopScores,
			// Token: 0x0400150E RID: 5390
			DownloadFriendsScores,
			// Token: 0x0400150F RID: 5391
			DownloadSurroundingScores,
			// Token: 0x04001510 RID: 5392
			SetAchievement
		}
	}
}
