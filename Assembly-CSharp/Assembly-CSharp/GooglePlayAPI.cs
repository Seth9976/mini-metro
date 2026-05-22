using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Metro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SocialPlatforms;

// Token: 0x020002A4 RID: 676
public class GooglePlayAPI
{
	// Token: 0x17000776 RID: 1910
	// (get) Token: 0x06001D6E RID: 7534 RVA: 0x000C7BD2 File Offset: 0x000C5DD2
	public static GooglePlayAPI Instance
	{
		get
		{
			if (GooglePlayAPI._instance == null)
			{
				GooglePlayAPI._instance = new GooglePlayAPI();
			}
			return GooglePlayAPI._instance;
		}
	}

	// Token: 0x17000777 RID: 1911
	// (get) Token: 0x06001D6F RID: 7535 RVA: 0x000C7BEA File Offset: 0x000C5DEA
	public bool AreAchievementsAvailable
	{
		get
		{
			return this._areAchievementsLoaded;
		}
	}

	// Token: 0x06001D70 RID: 7536 RVA: 0x000C7BF2 File Offset: 0x000C5DF2
	public bool Initialize(bool isDebug)
	{
		this._isInitialized = true;
		return this._isInitialized;
	}

	// Token: 0x06001D71 RID: 7537 RVA: 0x000C7C01 File Offset: 0x000C5E01
	public bool CanAuthenticate()
	{
		return this._isInitialized;
	}

	// Token: 0x06001D72 RID: 7538 RVA: 0x000C7C09 File Offset: 0x000C5E09
	public bool IsAuthenticated()
	{
		return Application.isEditor && this._isAuthenticated;
	}

	// Token: 0x06001D73 RID: 7539 RVA: 0x000C7C1A File Offset: 0x000C5E1A
	public bool Authenticate(GooglePlayAPI.AuthenticationStyle authenticationStyle, [NotNull] UnityAction<bool> callback)
	{
		if (Application.isEditor)
		{
			this._isAuthenticated = true;
			this.LoadAchievements();
			callback(this._isAuthenticated);
			return true;
		}
		return true;
	}

	// Token: 0x06001D74 RID: 7540 RVA: 0x000C7C3F File Offset: 0x000C5E3F
	public void HandleSignOut()
	{
		this._isAuthenticated = false;
		this._isLeaderboardRequestComplete = false;
		this._isAchievementRequestComplete = false;
		this._dataLoaded = null;
		this._isCloudSynced = false;
		this._completedAchievements.Clear();
		this._areAchievementsLoaded = false;
	}

	// Token: 0x06001D75 RID: 7541 RVA: 0x000C7C76 File Offset: 0x000C5E76
	public bool ShowLeaderboardUI([NotNull] Leaderboard leaderboard)
	{
		return !string.IsNullOrEmpty(this.GetLeaderboardPlatformId(leaderboard.Id));
	}

	// Token: 0x06001D76 RID: 7542 RVA: 0x00004B87 File Offset: 0x00002D87
	public void ShowAchievementUI(Action callbackOnClose)
	{
	}

	// Token: 0x06001D77 RID: 7543 RVA: 0x000C7C8E File Offset: 0x000C5E8E
	private void LoadAchievements()
	{
		global::Metro.Debug.Log("GooglePlay: Loading achievements.");
		if (Application.isEditor)
		{
			this._areAchievementsLoaded = true;
			return;
		}
	}

	// Token: 0x06001D78 RID: 7544 RVA: 0x000C7CA9 File Offset: 0x000C5EA9
	public bool IsAchievementComplete(string achievementID)
	{
		return this.AreAchievementsAvailable && this._completedAchievements.Contains(achievementID);
	}

	// Token: 0x06001D79 RID: 7545 RVA: 0x000C7CC1 File Offset: 0x000C5EC1
	public bool IsCloudDataSynced()
	{
		return this._isCloudSynced;
	}

	// Token: 0x06001D7A RID: 7546 RVA: 0x000C7CC9 File Offset: 0x000C5EC9
	public bool IsCloudReady()
	{
		return this._isAuthenticated;
	}

	// Token: 0x06001D7B RID: 7547 RVA: 0x000C7CD1 File Offset: 0x000C5ED1
	public bool SetLeaderboardScore(string leaderBoardId, int score, int time, string metadata)
	{
		bool isAuthenticated = this._isAuthenticated;
		return false;
	}

	// Token: 0x06001D7C RID: 7548 RVA: 0x000C7CDB File Offset: 0x000C5EDB
	private string GetLeaderboardPlatformId(string leaderboardID)
	{
		return "";
	}

	// Token: 0x06001D7D RID: 7549 RVA: 0x000C7CE2 File Offset: 0x000C5EE2
	public bool RequestLocalLeaderboardEntry(string leaderboardId, bool weekOnly)
	{
		if (!this._isAuthenticated)
		{
			return false;
		}
		bool isEditor = Application.isEditor;
		return false;
	}

	// Token: 0x06001D7E RID: 7550 RVA: 0x000C7CF5 File Offset: 0x000C5EF5
	public bool RequestLeaderboardEntries(string leaderboardId, bool weekOnly, bool topScores, LeaderboardEntryType entryType)
	{
		if (!this._isAuthenticated)
		{
			global::Metro.Debug.Log("GooglePlay: Ignoring RequestLeaderboardEntries({0}, {1}) because the player is not authenticated.", new object[] { leaderboardId, weekOnly });
			return false;
		}
		bool isEditor = Application.isEditor;
		return false;
	}

	// Token: 0x06001D7F RID: 7551 RVA: 0x000C7D28 File Offset: 0x000C5F28
	public void CancelLeaderboardRequest()
	{
		global::Metro.Debug.Log("GooglePlay: Cancelling leaderboard request {0}.", new object[] { this._currentLeaderboardRequestId });
		this._currentLeaderboardRequestId += 1U;
		this._isLeaderboardRequestComplete = true;
		this._leaderboardEntries.Clear();
		this._playerLeaderboardEntry = null;
	}

	// Token: 0x06001D80 RID: 7552 RVA: 0x000C7D7C File Offset: 0x000C5F7C
	private string ResolveUserName(string id)
	{
		string text;
		if (this.userNames.TryGetValue(id, out text))
		{
			return text;
		}
		return null;
	}

	// Token: 0x06001D81 RID: 7553 RVA: 0x000C7D9C File Offset: 0x000C5F9C
	private bool AddScore(IScore score, string userName, LeaderboardEntryType type, bool ignoreRank = false)
	{
		if (score == null)
		{
			global::Metro.Debug.Log("GooglePlay: Ignoring null score of expected type {0}.", new object[] { type });
			return false;
		}
		int num = (int)score.value;
		int rank = score.rank;
		if (num == 0 || rank == 0)
		{
			global::Metro.Debug.Log("GooglePlay: Ignoring score with value {0} and rank {1}.", new object[] { num, rank });
			return false;
		}
		if (this._leaderboardUsers.Contains(score.userID))
		{
			if (rank > 0 && type == LeaderboardEntryType.LOCAL)
			{
				global::Metro.Debug.Log("GooglePlay: Attempting to update local player's rank to {0}.", new object[] { rank });
				foreach (LeaderboardEntry leaderboardEntry in this._leaderboardEntries)
				{
					if (leaderboardEntry.Type == LeaderboardEntryType.LOCAL)
					{
						global::Metro.Debug.Log("GooglePlay: Found existing local score with value {0}, replacing it with this one (value {1}, rank {2}).", new object[] { leaderboardEntry.Rank, num, rank });
						if (leaderboardEntry.Rank < 0L)
						{
							leaderboardEntry.Rank = (long)rank;
							return true;
						}
					}
				}
			}
			global::Metro.Debug.Log("GooglePlay: Ignoring score with duplicate user id {0}.", new object[] { score.userID });
			return false;
		}
		LeaderboardEntry leaderboardEntry2 = new LeaderboardEntry(userName, type, num, (long)(ignoreRank ? (-1) : rank));
		leaderboardEntry2.Id = score.userID;
		leaderboardEntry2.Date = score.date;
		global::Metro.Debug.Log("GooglePlay: Adding {0}.", new object[] { leaderboardEntry2 });
		this._leaderboardEntries.Add(leaderboardEntry2);
		this._leaderboardUsers.Add(score.userID);
		return true;
	}

	// Token: 0x06001D82 RID: 7554 RVA: 0x000C7CE2 File Offset: 0x000C5EE2
	public bool SetAchievement(string achievementID)
	{
		if (!this._isAuthenticated)
		{
			return false;
		}
		bool isEditor = Application.isEditor;
		return false;
	}

	// Token: 0x06001D83 RID: 7555 RVA: 0x000C7F50 File Offset: 0x000C6150
	public bool IsAchievementRequestComplete()
	{
		return this._isAchievementRequestComplete;
	}

	// Token: 0x06001D84 RID: 7556 RVA: 0x000C7F58 File Offset: 0x000C6158
	public bool IsLeaderboardRequestComplete()
	{
		return this._isLeaderboardRequestComplete;
	}

	// Token: 0x17000778 RID: 1912
	// (get) Token: 0x06001D85 RID: 7557 RVA: 0x000C7F60 File Offset: 0x000C6160
	public int DownloadedLeaderboardEntryCount
	{
		get
		{
			return this._leaderboardEntries.Count;
		}
	}

	// Token: 0x06001D86 RID: 7558 RVA: 0x000C7F6D File Offset: 0x000C616D
	public LeaderboardEntry GetDownloadedLeaderboardEntry(int index)
	{
		if (index > this._leaderboardEntries.Count)
		{
			return null;
		}
		return this._leaderboardEntries[index];
	}

	// Token: 0x17000779 RID: 1913
	// (get) Token: 0x06001D87 RID: 7559 RVA: 0x000C7F8B File Offset: 0x000C618B
	public LeaderboardEntry DownloadedPlayerLeaderboardEntry
	{
		get
		{
			return this._playerLeaderboardEntry;
		}
	}

	// Token: 0x06001D88 RID: 7560 RVA: 0x000C7F93 File Offset: 0x000C6193
	public ulong GetLeaderboardSize(string id)
	{
		if (this._leaderboardsSize != null && this._leaderboardsSize.ContainsKey(id))
		{
			return this._leaderboardsSize[id];
		}
		return 0UL;
	}

	// Token: 0x06001D89 RID: 7561 RVA: 0x000C7FBA File Offset: 0x000C61BA
	private void ResetLeaderboardEntries()
	{
		this._leaderboardEntries.Clear();
		this._leaderboardUsers.Clear();
		this._playerLeaderboardEntry = null;
	}

	// Token: 0x06001D8A RID: 7562 RVA: 0x000C7FD9 File Offset: 0x000C61D9
	public void LoadGameData()
	{
		global::Metro.Debug.Log("GooglePlay: Attempting to load saved game from the cloud.");
	}

	// Token: 0x06001D8B RID: 7563 RVA: 0x000C7FE5 File Offset: 0x000C61E5
	public byte[] GetDataLoadedFromCloud()
	{
		return this._dataLoaded;
	}

	// Token: 0x06001D8C RID: 7564 RVA: 0x00004B87 File Offset: 0x00002D87
	public void WriteFileToCloud(byte[] data)
	{
	}

	// Token: 0x06001D8D RID: 7565 RVA: 0x00004B87 File Offset: 0x00002D87
	public void DeleteFileFromCloud()
	{
	}

	// Token: 0x04001440 RID: 5184
	private static GooglePlayAPI _instance;

	// Token: 0x04001441 RID: 5185
	private bool _isInitialized;

	// Token: 0x04001442 RID: 5186
	private readonly ISet<string> _completedAchievements = new HashSet<string>();

	// Token: 0x04001443 RID: 5187
	private bool _areAchievementsLoaded;

	// Token: 0x04001444 RID: 5188
	private bool _isAuthenticated;

	// Token: 0x04001445 RID: 5189
	private readonly List<LeaderboardEntry> _leaderboardEntries = new List<LeaderboardEntry>();

	// Token: 0x04001446 RID: 5190
	private LeaderboardEntry _playerLeaderboardEntry;

	// Token: 0x04001447 RID: 5191
	private readonly HashSet<string> _leaderboardUsers = new HashSet<string>();

	// Token: 0x04001448 RID: 5192
	private readonly Dictionary<string, ulong> _leaderboardsSize = new Dictionary<string, ulong>();

	// Token: 0x04001449 RID: 5193
	private bool _isAchievementRequestComplete;

	// Token: 0x0400144A RID: 5194
	private bool _isLeaderboardRequestComplete;

	// Token: 0x0400144B RID: 5195
	private uint _currentLeaderboardRequestId = 1U;

	// Token: 0x0400144C RID: 5196
	private bool _isCloudSynced;

	// Token: 0x0400144D RID: 5197
	private byte[] _dataLoaded;

	// Token: 0x0400144E RID: 5198
	private readonly Dictionary<string, string> userNames = new Dictionary<string, string>();

	// Token: 0x0400144F RID: 5199
	private const string saveGameFileName = "profile.json";

	// Token: 0x020002A5 RID: 677
	public enum AuthenticationStyle
	{
		// Token: 0x04001451 RID: 5201
		SILENT,
		// Token: 0x04001452 RID: 5202
		MANUAL
	}
}
