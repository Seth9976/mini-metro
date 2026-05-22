using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using Metro;
using UI;
using UnityEngine;

// Token: 0x020002A1 RID: 673
public class GOGPlatform : Platform
{
	// Token: 0x1700076E RID: 1902
	// (get) Token: 0x06001D4F RID: 7503 RVA: 0x0000F230 File Offset: 0x0000D430
	public override bool HasSocialLeaderboard
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700076F RID: 1903
	// (get) Token: 0x06001D50 RID: 7504 RVA: 0x0000F230 File Offset: 0x0000D430
	public override bool HasPersistentLeaderboard
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000770 RID: 1904
	// (get) Token: 0x06001D51 RID: 7505 RVA: 0x0000F230 File Offset: 0x0000D430
	public override bool HasDailyLeaderboard
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001D52 RID: 7506 RVA: 0x000C727C File Offset: 0x000C547C
	public override bool Start()
	{
		base.Id = "gog";
		base.HistogramPlatformId = "steam";
		base.LeaderboardState = PlatformLeaderboardState.WaitingOnInitialization;
		IntPtr zero = IntPtr.Zero;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		try
		{
			this.started = GalaxyAPI.Init(GOGPlatform.clientId, GOGPlatform.clientSecret, zero) == 1;
		}
		catch (Exception ex)
		{
			global::Metro.Debug.Log("GOG: Caught exception when attempting to initialise.");
			global::Metro.Debug.Log("{0}", new object[] { ex.ToString() });
			this.started = false;
		}
		float realtimeSinceStartup2 = Time.realtimeSinceStartup;
		global::Metro.Debug.Log("GOG: GalaxyAPI.Init() took {0}s.", new object[] { realtimeSinceStartup2 - realtimeSinceStartup });
		if (!this.started)
		{
			this.authState = GOGPlatform.Unauthorised;
			if (base.LeaderboardState == PlatformLeaderboardState.WaitingOnInitialization)
			{
				base.LeaderboardState = PlatformLeaderboardState.NotLoggedIn;
			}
			global::Metro.Debug.Log("GOG: Failed to initialise.");
			return false;
		}
		global::Metro.Debug.Log("GOG: Initialised at time {0}.", new object[] { Time.realtimeSinceStartup });
		return true;
	}

	// Token: 0x06001D53 RID: 7507 RVA: 0x000C7378 File Offset: 0x000C5578
	public override void Stop()
	{
		if (this.started)
		{
			global::Metro.Debug.Log("GOG: Stopping.");
			GalaxyAPI.Shutdown();
			this.started = false;
		}
	}

	// Token: 0x06001D54 RID: 7508 RVA: 0x000C7398 File Offset: 0x000C5598
	public override void Update()
	{
		if (!this.started)
		{
			return;
		}
		GalaxyAPI.Update();
		if (!this.hasWaitedOnAchievements)
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			while (GalaxyAPI.AreAchievementsReady() == 0 && GalaxyAPI.GetAuthState() != GOGPlatform.Unauthorised)
			{
				Thread.Sleep(500);
				GalaxyAPI.Update();
				if (Time.realtimeSinceStartup - realtimeSinceStartup > 10f)
				{
					break;
				}
			}
			this.hasWaitedOnAchievements = true;
		}
		if (!this.hasSyncedProfile && GalaxyAPI.AreAchievementsReady() == 1)
		{
			base.SyncAchievements();
			this.hasSyncedProfile = true;
			global::Metro.Debug.Log("GOG: Synchronised achievements at time {0}.", new object[] { Time.realtimeSinceStartup });
		}
		if (!this.hasSyncedHighScores && GalaxyAPI.AreLeaderboardsReady() == 1)
		{
			base.SyncHighScores();
			this.hasSyncedHighScores = true;
			global::Metro.Debug.Log("GOG: Synchronised high scores at time {0}.", new object[] { Time.realtimeSinceStartup });
		}
		int num = GalaxyAPI.GetAuthState();
		if (this.authState != num)
		{
			this.authState = num;
			base.OnConnectionChange();
			if (this.authState == GOGPlatform.Unauthorised)
			{
				base.LeaderboardState = PlatformLeaderboardState.NotLoggedIn;
			}
		}
		if (base.LeaderboardState == PlatformLeaderboardState.WaitingOnInitialization && this.authState == GOGPlatform.Authorised)
		{
			base.LeaderboardState = PlatformLeaderboardState.Available;
		}
		if (this.currentRequest != null && this.currentRequest.Finish())
		{
			if (this.currentRequest.leaderboard != null)
			{
				Leaderboard leaderboard = this.currentRequest.leaderboard;
				if (this.isRequestModifyingLeaderboard && this.NextLeaderboard != leaderboard)
				{
					this.FinishLeaderboardLoad(leaderboard);
				}
			}
			this.currentRequest = null;
		}
		while (this.requests.Count > 0 && this.currentRequest == null)
		{
			GOGPlatform.PlatformRequest platformRequest = null;
			if (GalaxyAPI.AreLeaderboardsReady() == 1 && GalaxyAPI.AreAchievementsReady() == 1)
			{
				platformRequest = this.requests[0];
			}
			else if (GalaxyAPI.AreLeaderboardsReady() == 1)
			{
				platformRequest = this.NextLeaderboardRequest;
			}
			else if (GalaxyAPI.AreAchievementsReady() == 1)
			{
				platformRequest = this.NextAchievementRequest;
			}
			if (platformRequest == null)
			{
				break;
			}
			this.requests.Remove(platformRequest);
			if (platformRequest.Start())
			{
				this.currentRequest = platformRequest;
				this.isRequestModifyingLeaderboard |= this.currentRequest.leaderboard != null && this.currentRequest.type > GOGPlatform.PlatformRequest.Type.UploadScore;
			}
			else if (platformRequest.leaderboard != null && this.isRequestModifyingLeaderboard && this.NextLeaderboard != platformRequest.leaderboard)
			{
				this.FinishLeaderboardLoad(platformRequest.leaderboard);
			}
		}
	}

	// Token: 0x17000771 RID: 1905
	// (get) Token: 0x06001D55 RID: 7509 RVA: 0x000C75E8 File Offset: 0x000C57E8
	private GOGPlatform.PlatformRequest NextLeaderboardRequest
	{
		get
		{
			for (int i = 0; i < this.requests.Count; i++)
			{
				if (this.requests[i].leaderboard != null)
				{
					return this.requests[i];
				}
			}
			return null;
		}
	}

	// Token: 0x17000772 RID: 1906
	// (get) Token: 0x06001D56 RID: 7510 RVA: 0x000C762C File Offset: 0x000C582C
	private GOGPlatform.PlatformRequest NextAchievementRequest
	{
		get
		{
			for (int i = 0; i < this.requests.Count; i++)
			{
				if (this.requests[i].leaderboard == null)
				{
					return this.requests[i];
				}
			}
			return null;
		}
	}

	// Token: 0x17000773 RID: 1907
	// (get) Token: 0x06001D57 RID: 7511 RVA: 0x000C7670 File Offset: 0x000C5870
	public override string LocaleId
	{
		get
		{
			bool flag = this.started;
			return base.LocaleId;
		}
	}

	// Token: 0x06001D58 RID: 7512 RVA: 0x000C7680 File Offset: 0x000C5880
	public override void AddLoginInterfaceToLeaderboard(Panel leaderboardPanel)
	{
		Label label = leaderboardPanel.AddParagraph(new StringKey(StringId.LEADERBOARD_CONNECT_REQUEST, new Dictionary<StringParameterId, string> { 
		{
			StringParameterId.SERVICE,
			LocaleDatabase.Instance.CurrentLocale.IllativeFormat("GOG Galaxy")
		} }), LeaderboardPanel.MessageFont, TextJustification.Center, 12f, 4f, 1);
		label.SetAnchor(0.5f, 1f);
		label.x += leaderboardPanel.Width * 0.5f;
	}

	// Token: 0x06001D59 RID: 7513 RVA: 0x000C76FC File Offset: 0x000C58FC
	protected override void SetRichPresence(string location, bool isLocationTranslated, string mode = "", int score = 0)
	{
		if (!this.started)
		{
			return;
		}
		GalaxyAPI.SetRichPresence(location);
	}

	// Token: 0x06001D5A RID: 7514 RVA: 0x000C770D File Offset: 0x000C590D
	public override bool UploadScore(Leaderboard leaderboard, int score, int dayCount, bool force = false)
	{
		if (!this.started)
		{
			return false;
		}
		this.AddRequest(GOGPlatform.PlatformRequest.UploadScoreRequest(leaderboard, score, force));
		return true;
	}

	// Token: 0x06001D5B RID: 7515 RVA: 0x000C7729 File Offset: 0x000C5929
	public override bool DownloadScores(Leaderboard leaderboard, bool lowPriority = false)
	{
		return this.started && this.PopulateLeaderboard(leaderboard, false, lowPriority);
	}

	// Token: 0x06001D5C RID: 7516 RVA: 0x000C7740 File Offset: 0x000C5940
	public override bool IsLeaderboardDownloading(Leaderboard leaderboard)
	{
		GOGPlatform.PlatformRequest platformRequest = this.currentRequest;
		if (((platformRequest != null) ? platformRequest.leaderboard : null) == leaderboard)
		{
			return true;
		}
		using (List<GOGPlatform.PlatformRequest>.Enumerator enumerator = this.requests.GetEnumerator())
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

	// Token: 0x06001D5D RID: 7517 RVA: 0x000C77B4 File Offset: 0x000C59B4
	public override bool CompleteAchievement(Achievement achievement, bool showNotification)
	{
		if (!this.started)
		{
			return false;
		}
		global::Metro.Debug.Log("GOG: Completing achievement '{0}'.", new object[] { achievement.Id });
		this.AddRequest(GOGPlatform.PlatformRequest.AchievementRequest(achievement));
		return true;
	}

	// Token: 0x06001D5E RID: 7518 RVA: 0x000C77E6 File Offset: 0x000C59E6
	public override bool IsAchievementCompleted(AchievementDefinition achievement)
	{
		return this.started && GalaxyAPI.GetAchievement(achievement.Id) == 1;
	}

	// Token: 0x06001D5F RID: 7519 RVA: 0x000C7800 File Offset: 0x000C5A00
	public override bool SaveScreenshot(Texture2D screenshot, CityDefinition city, string tag)
	{
		return base.SaveScreenshot(screenshot, city, tag);
	}

	// Token: 0x17000774 RID: 1908
	// (get) Token: 0x06001D60 RID: 7520 RVA: 0x000C780B File Offset: 0x000C5A0B
	public override LocalizedString ScreenshotMessage
	{
		get
		{
			bool flag = this.started;
			return base.ScreenshotMessage;
		}
	}

	// Token: 0x06001D61 RID: 7521 RVA: 0x000C781C File Offset: 0x000C5A1C
	private void AddRequest(GOGPlatform.PlatformRequest request)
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

	// Token: 0x06001D62 RID: 7522 RVA: 0x000C7874 File Offset: 0x000C5A74
	private bool PopulateLeaderboard(Leaderboard leaderboard, bool force = false, bool lowPriority = false)
	{
		if (force || leaderboard.NeedsPopulating)
		{
			leaderboard.Clear();
			this.AddRequest(GOGPlatform.PlatformRequest.DownloadScoresRequest(leaderboard, GOGPlatform.PlatformRequest.Type.DownloadLocalScore, lowPriority));
			this.AddRequest(GOGPlatform.PlatformRequest.DownloadScoresRequest(leaderboard, GOGPlatform.PlatformRequest.Type.DownloadTopScores, lowPriority));
			this.AddRequest(GOGPlatform.PlatformRequest.DownloadScoresRequest(leaderboard, GOGPlatform.PlatformRequest.Type.DownloadSurroundingScores, lowPriority));
			this.AddRequest(GOGPlatform.PlatformRequest.DownloadScoresRequest(leaderboard, GOGPlatform.PlatformRequest.Type.DownloadFriendsScores, lowPriority));
		}
		return true;
	}

	// Token: 0x17000775 RID: 1909
	// (get) Token: 0x06001D63 RID: 7523 RVA: 0x000C78CB File Offset: 0x000C5ACB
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

	// Token: 0x06001D64 RID: 7524 RVA: 0x000C78F0 File Offset: 0x000C5AF0
	private void FinishLeaderboardLoad(Leaderboard leaderboard)
	{
		this.isRequestModifyingLeaderboard = false;
		int num = GalaxyAPI.GetLeaderboardEntryCount(leaderboard.Id);
		if (num == -1)
		{
			num = 0;
		}
		leaderboard.Count = num;
		leaderboard.OnLoad(true);
		base.SyncPlayerScore(leaderboard, false);
	}

	// Token: 0x06001D65 RID: 7525 RVA: 0x0000F230 File Offset: 0x0000D430
	public override bool SupportsUgc()
	{
		return true;
	}

	// Token: 0x04001426 RID: 5158
	private static int Authorising = 0;

	// Token: 0x04001427 RID: 5159
	private static int Authorised = 1;

	// Token: 0x04001428 RID: 5160
	private static int Unauthorised = 2;

	// Token: 0x04001429 RID: 5161
	private bool started;

	// Token: 0x0400142A RID: 5162
	private int authState = GOGPlatform.Authorising;

	// Token: 0x0400142B RID: 5163
	private bool hasWaitedOnAchievements;

	// Token: 0x0400142C RID: 5164
	private bool hasSyncedProfile;

	// Token: 0x0400142D RID: 5165
	private bool hasSyncedHighScores;

	// Token: 0x0400142E RID: 5166
	private List<GOGPlatform.PlatformRequest> requests = new List<GOGPlatform.PlatformRequest>();

	// Token: 0x0400142F RID: 5167
	private GOGPlatform.PlatformRequest currentRequest;

	// Token: 0x04001430 RID: 5168
	private bool isRequestModifyingLeaderboard;

	// Token: 0x04001431 RID: 5169
	private static string clientId = "48138032505546579";

	// Token: 0x04001432 RID: 5170
	private static string clientSecret = "350e7ed4a7809b30397c455b6866ad60d033e0d78f35bf7908a7d6c1a084b1cf";

	// Token: 0x020002A2 RID: 674
	private class PlatformRequest
	{
		// Token: 0x06001D68 RID: 7528 RVA: 0x000C7974 File Offset: 0x000C5B74
		public bool Start()
		{
			if (this.leaderboard != null && !this.leaderboard.IsKnownToPlatform)
			{
				return GalaxyAPI.CreateLeaderboard(this.leaderboard.Id, this.leaderboard.Name) == 1;
			}
			switch (this.type)
			{
			case GOGPlatform.PlatformRequest.Type.UploadScore:
				return GalaxyAPI.SetLeaderboardScore(this.leaderboard.Id, this.score, this.force ? 1 : 0) == 1;
			case GOGPlatform.PlatformRequest.Type.DownloadTopScores:
				return GalaxyAPI.RequestTopLeaderboardEntries(this.leaderboard.Id) == 1;
			case GOGPlatform.PlatformRequest.Type.DownloadLocalScore:
				return GalaxyAPI.RequestLocalLeaderboardEntry(this.leaderboard.Id) == 1;
			case GOGPlatform.PlatformRequest.Type.DownloadFriendsScores:
				return GalaxyAPI.RequestFriendsLeaderboardEntries(this.leaderboard.Id) == 1;
			case GOGPlatform.PlatformRequest.Type.DownloadSurroundingScores:
				return GalaxyAPI.RequestSurroundingLeaderboardEntries(this.leaderboard.Id) == 1;
			case GOGPlatform.PlatformRequest.Type.SetAchievement:
				return GalaxyAPI.SetAchievement(this.achievement.Id) == 1;
			default:
				return false;
			}
		}

		// Token: 0x06001D69 RID: 7529 RVA: 0x000C7A6C File Offset: 0x000C5C6C
		public bool Finish()
		{
			if (this.type == GOGPlatform.PlatformRequest.Type.SetAchievement)
			{
				return GalaxyAPI.IsAchievementRequestFinished() == 1;
			}
			if (GalaxyAPI.IsLeaderboardRequestFinished() != 1)
			{
				return false;
			}
			if (!this.leaderboard.IsKnownToPlatform)
			{
				this.leaderboard.IsKnownToPlatform = true;
				this.Start();
				return false;
			}
			if (this.type != GOGPlatform.PlatformRequest.Type.UploadScore)
			{
				bool flag = this.type == GOGPlatform.PlatformRequest.Type.DownloadFriendsScores;
				int retrievedLeaderboardEntryCount = GalaxyAPI.GetRetrievedLeaderboardEntryCount();
				for (int i = 0; i < retrievedLeaderboardEntryCount; i++)
				{
					int num = 0;
					int num2 = 0;
					bool flag2 = false;
					bool flag3 = false;
					IntPtr retrievedLeaderboardEntry = GalaxyAPI.GetRetrievedLeaderboardEntry(i, ref num, ref num2, ref flag2, ref flag3);
					if (!(retrievedLeaderboardEntry == IntPtr.Zero))
					{
						string text = "";
						try
						{
							text = Marshal.PtrToStringAnsi(retrievedLeaderboardEntry);
						}
						catch
						{
							text = "";
						}
						LeaderboardEntryType leaderboardEntryType = LeaderboardEntryType.GLOBAL;
						if (flag2)
						{
							leaderboardEntryType = LeaderboardEntryType.LOCAL;
						}
						else if (flag3)
						{
							leaderboardEntryType = LeaderboardEntryType.FRIEND;
						}
						LeaderboardEntry leaderboardEntry = new LeaderboardEntry(text, leaderboardEntryType, num, (long)(flag ? (-1) : num2));
						this.leaderboard.AddEntry(leaderboardEntry);
					}
				}
			}
			return true;
		}

		// Token: 0x06001D6A RID: 7530 RVA: 0x000C7B70 File Offset: 0x000C5D70
		public static GOGPlatform.PlatformRequest AchievementRequest(Achievement achievement)
		{
			return new GOGPlatform.PlatformRequest
			{
				achievement = achievement,
				type = GOGPlatform.PlatformRequest.Type.SetAchievement,
				lowPriority = false
			};
		}

		// Token: 0x06001D6B RID: 7531 RVA: 0x000C7B8C File Offset: 0x000C5D8C
		public static GOGPlatform.PlatformRequest UploadScoreRequest(Leaderboard leaderboard, int score, bool force)
		{
			return new GOGPlatform.PlatformRequest
			{
				leaderboard = leaderboard,
				type = GOGPlatform.PlatformRequest.Type.UploadScore,
				score = score,
				lowPriority = false,
				force = force
			};
		}

		// Token: 0x06001D6C RID: 7532 RVA: 0x000C7BB6 File Offset: 0x000C5DB6
		public static GOGPlatform.PlatformRequest DownloadScoresRequest(Leaderboard leaderboard, GOGPlatform.PlatformRequest.Type requestType, bool lowPriority = false)
		{
			return new GOGPlatform.PlatformRequest
			{
				leaderboard = leaderboard,
				type = requestType,
				lowPriority = lowPriority
			};
		}

		// Token: 0x04001433 RID: 5171
		public Achievement achievement;

		// Token: 0x04001434 RID: 5172
		public Leaderboard leaderboard;

		// Token: 0x04001435 RID: 5173
		public GOGPlatform.PlatformRequest.Type type;

		// Token: 0x04001436 RID: 5174
		public int score;

		// Token: 0x04001437 RID: 5175
		public bool lowPriority;

		// Token: 0x04001438 RID: 5176
		public bool force;

		// Token: 0x020002A3 RID: 675
		public enum Type
		{
			// Token: 0x0400143A RID: 5178
			UploadScore,
			// Token: 0x0400143B RID: 5179
			DownloadTopScores,
			// Token: 0x0400143C RID: 5180
			DownloadLocalScore,
			// Token: 0x0400143D RID: 5181
			DownloadFriendsScores,
			// Token: 0x0400143E RID: 5182
			DownloadSurroundingScores,
			// Token: 0x0400143F RID: 5183
			SetAchievement
		}
	}
}
