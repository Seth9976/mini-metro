using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Metro;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

// Token: 0x020002E9 RID: 745
public class PlayFabService
{
	// Token: 0x170007D7 RID: 2007
	// (get) Token: 0x06001F8E RID: 8078 RVA: 0x000CECB8 File Offset: 0x000CCEB8
	public static PlayFabService Instance
	{
		get
		{
			if (PlayFabService.g_instance == null)
			{
				PlayFabService.g_instance = new PlayFabService();
			}
			return PlayFabService.g_instance;
		}
	}

	// Token: 0x170007D8 RID: 2008
	// (get) Token: 0x06001F8F RID: 8079 RVA: 0x000CECD0 File Offset: 0x000CCED0
	public bool IsAuthenticated
	{
		get
		{
			return this.m_isAuthenticated;
		}
	}

	// Token: 0x170007D9 RID: 2009
	// (get) Token: 0x06001F90 RID: 8080 RVA: 0x000CECD8 File Offset: 0x000CCED8
	public string PlayerId
	{
		get
		{
			return this.m_playerId;
		}
	}

	// Token: 0x06001F91 RID: 8081 RVA: 0x000CECE0 File Offset: 0x000CCEE0
	public bool LogInWithDeveloperId()
	{
		if (!Application.isEditor)
		{
			global::Metro.Debug.Log("PlayFabService: Preventing developer id login on retail build.");
			return false;
		}
		global::Metro.Debug.Log("PlayFabService: Authenticating via custom id.");
		if (this.m_isAuthenticated)
		{
			global::Metro.Debug.Log("PlayFabService: Already authenticated.");
			return true;
		}
		string text = null;
		if (PlayerPrefs.HasKey("PlayFabCustomId"))
		{
			text = PlayerPrefs.GetString("PlayFabCustomId");
		}
		if (string.IsNullOrEmpty(text))
		{
			text = Guid.NewGuid().ToString();
			PlayerPrefs.SetString("PlayFabCustomId", text);
		}
		LoginWithCustomIDRequest loginWithCustomIDRequest = new LoginWithCustomIDRequest();
		loginWithCustomIDRequest.TitleId = PlayFabSettings.TitleId;
		loginWithCustomIDRequest.CreateAccount = new bool?(true);
		loginWithCustomIDRequest.CustomId = text;
		loginWithCustomIDRequest.InfoRequestParameters = new GetPlayerCombinedInfoRequestParams
		{
			GetPlayerProfile = true,
			ProfileConstraints = new PlayerProfileViewConstraints
			{
				ShowDisplayName = true
			}
		};
		PlayFabClientAPI.LoginWithCustomID(loginWithCustomIDRequest, delegate(LoginResult result)
		{
			global::Metro.Debug.Log("PlayFabService: Authenticated successfully.");
			this.OnLoggedIn(result, SystemInfo.deviceName);
		}, delegate(PlayFabError error)
		{
			global::Metro.Debug.Log(string.Format("PlayFabService: Failed to authenticate.\n{0}", error));
		}, null, null);
		return true;
	}

	// Token: 0x06001F92 RID: 8082 RVA: 0x000CEDD8 File Offset: 0x000CCFD8
	public bool LogInWithGooglePlayGamesServices(string authCode, [CanBeNull] string username)
	{
		global::Metro.Debug.Log("PlayFabService: Authenticating via Google Play Games Services. username = " + username);
		if (this.m_isAuthenticated)
		{
			global::Metro.Debug.Log("PlayFabService: Already authenticated.");
			return true;
		}
		LoginWithGooglePlayGamesServicesRequest loginWithGooglePlayGamesServicesRequest = new LoginWithGooglePlayGamesServicesRequest();
		loginWithGooglePlayGamesServicesRequest.TitleId = PlayFabSettings.TitleId;
		loginWithGooglePlayGamesServicesRequest.ServerAuthCode = authCode;
		loginWithGooglePlayGamesServicesRequest.CreateAccount = new bool?(true);
		loginWithGooglePlayGamesServicesRequest.InfoRequestParameters = new GetPlayerCombinedInfoRequestParams
		{
			GetPlayerProfile = true,
			ProfileConstraints = new PlayerProfileViewConstraints
			{
				ShowDisplayName = true
			}
		};
		PlayFabClientAPI.LoginWithGooglePlayGamesServices(loginWithGooglePlayGamesServicesRequest, delegate(LoginResult result)
		{
			global::Metro.Debug.Log("PlayFabService: Authenticated successfully.");
			this.OnLoggedIn(result, username);
		}, delegate(PlayFabError error)
		{
			global::Metro.Debug.Log(string.Format("PlayFabService: Failed to authenticate.\n{0}", error));
		}, null, null);
		return true;
	}

	// Token: 0x06001F93 RID: 8083 RVA: 0x000CEE9C File Offset: 0x000CD09C
	public bool UpdateStatistic(string statisticName, int statisticValue, Action<bool> callback = null)
	{
		if (!this.m_isAuthenticated)
		{
			global::Metro.Debug.Log("PlayFabService: Authenticate before updating statistics.");
			return false;
		}
		if (this.m_isProcessingRequest)
		{
			global::Metro.Debug.Log("PlayFabService: Can't update statistics while waiting on another request.");
			return false;
		}
		global::Metro.Debug.Log(string.Format("PlayFabService: Updating statistic {0} to {1}.", statisticName, statisticValue));
		this.m_isProcessingRequest = true;
		PlayFabClientAPI.UpdatePlayerStatistics(new UpdatePlayerStatisticsRequest
		{
			Statistics = new List<StatisticUpdate>
			{
				new StatisticUpdate
				{
					StatisticName = statisticName,
					Value = statisticValue
				}
			}
		}, delegate(UpdatePlayerStatisticsResult result)
		{
			global::Metro.Debug.Log("PlayFabService: Updated statistic.");
			this.m_isProcessingRequest = false;
			Action<bool> callback2 = callback;
			if (callback2 == null)
			{
				return;
			}
			callback2(true);
		}, delegate(PlayFabError error)
		{
			global::Metro.Debug.Log(string.Format("PlayFabService: Failed to update statistic.\n{0}", error));
			this.m_isProcessingRequest = false;
			Action<bool> callback3 = callback;
			if (callback3 == null)
			{
				return;
			}
			callback3(false);
		}, null, null);
		return true;
	}

	// Token: 0x06001F94 RID: 8084 RVA: 0x000CEF4C File Offset: 0x000CD14C
	public bool GetLeaderboard(string statisticName, PlayFabService.LeaderboardStart start, int entryCount, Action<List<PlayerLeaderboardEntry>> callback)
	{
		if (!this.m_isAuthenticated)
		{
			global::Metro.Debug.Log("PlayFabService: Authenticate before getting leaderboard.");
			return false;
		}
		if (this.m_isProcessingRequest)
		{
			global::Metro.Debug.Log("PlayFabService: Can't get leaderboard while waiting on another request.");
			return false;
		}
		entryCount = Mathf.Clamp(entryCount, 1, 100);
		global::Metro.Debug.Log(string.Format("PlayFabService: Fetching {0} {1} entries from leaderboard {2}.", entryCount, start, statisticName));
		this.m_isProcessingRequest = true;
		if (start == PlayFabService.LeaderboardStart.Top)
		{
			PlayFabClientAPI.GetLeaderboard(new GetLeaderboardRequest
			{
				StatisticName = statisticName,
				MaxResultsCount = new int?(entryCount),
				ProfileConstraints = new PlayerProfileViewConstraints
				{
					ShowDisplayName = true
				}
			}, delegate(GetLeaderboardResult result)
			{
				this.m_isProcessingRequest = false;
				this.OnDownloadedLeaderboard(result.Leaderboard, callback);
			}, delegate(PlayFabError error)
			{
				global::Metro.Debug.Log(string.Format("PlayFabService: Failed to get leaderboard.\n{0}", error));
				this.m_isProcessingRequest = false;
				Action<List<PlayerLeaderboardEntry>> callback2 = callback;
				if (callback2 == null)
				{
					return;
				}
				callback2(null);
			}, null, null);
		}
		else
		{
			PlayFabClientAPI.GetLeaderboardAroundPlayer(new GetLeaderboardAroundPlayerRequest
			{
				StatisticName = statisticName,
				MaxResultsCount = new int?(entryCount),
				ProfileConstraints = new PlayerProfileViewConstraints
				{
					ShowDisplayName = true
				}
			}, delegate(GetLeaderboardAroundPlayerResult result)
			{
				this.m_isProcessingRequest = false;
				this.OnDownloadedLeaderboard(result.Leaderboard, callback);
			}, delegate(PlayFabError error)
			{
				global::Metro.Debug.Log(string.Format("PlayFabService: Failed to get leaderboard.\n{0}", error));
				this.m_isProcessingRequest = false;
				Action<List<PlayerLeaderboardEntry>> callback3 = callback;
				if (callback3 == null)
				{
					return;
				}
				callback3(null);
			}, null, null);
		}
		return true;
	}

	// Token: 0x06001F95 RID: 8085 RVA: 0x000CF05C File Offset: 0x000CD25C
	private void OnLoggedIn(LoginResult loginResult, string desiredUsername)
	{
		this.m_playerId = loginResult.PlayFabId;
		this.m_isAuthenticated = true;
		if (!string.IsNullOrEmpty(desiredUsername))
		{
			while (desiredUsername.Length < 3)
			{
				desiredUsername += " ";
			}
			if (desiredUsername.Length > 25)
			{
				desiredUsername = desiredUsername.Substring(0, 25);
			}
			string text = "";
			if (loginResult.InfoResultPayload != null && loginResult.InfoResultPayload.PlayerProfile != null)
			{
				text = loginResult.InfoResultPayload.PlayerProfile.DisplayName;
			}
			if (text != desiredUsername)
			{
				UpdateUserTitleDisplayNameRequest updateUserTitleDisplayNameRequest = new UpdateUserTitleDisplayNameRequest();
				updateUserTitleDisplayNameRequest.DisplayName = desiredUsername;
				PlayFabClientAPI.UpdateUserTitleDisplayName(updateUserTitleDisplayNameRequest, delegate(UpdateUserTitleDisplayNameResult result)
				{
					global::Metro.Debug.Log("PlayFabService: Succeeded in setting player's display name.");
				}, delegate(PlayFabError error)
				{
					global::Metro.Debug.Log(string.Format("PlayFabService: Failed to set player's display name.\n{0}", error));
				}, null, null);
			}
		}
	}

	// Token: 0x06001F96 RID: 8086 RVA: 0x000CF13C File Offset: 0x000CD33C
	private void OnDownloadedLeaderboard(List<PlayerLeaderboardEntry> leaderboardEntries, Action<List<PlayerLeaderboardEntry>> callback)
	{
		if (leaderboardEntries == null)
		{
			global::Metro.Debug.Log("PlayFabService: Fetched null leaderboard.");
		}
		else
		{
			global::Metro.Debug.Log(string.Format("PlayFabService: Fetched {0} leaderboard entries.", leaderboardEntries.Count));
			foreach (PlayerLeaderboardEntry playerLeaderboardEntry in leaderboardEntries)
			{
				global::Metro.Debug.Log(string.Format("PlayFabService: Found entry #{0} {1}: {2}.", playerLeaderboardEntry.Position, playerLeaderboardEntry.DisplayName, playerLeaderboardEntry.StatValue));
			}
		}
		if (callback != null)
		{
			callback(leaderboardEntries);
		}
	}

	// Token: 0x0400154A RID: 5450
	private bool m_isAuthenticated;

	// Token: 0x0400154B RID: 5451
	private string m_playerId;

	// Token: 0x0400154C RID: 5452
	private bool m_isProcessingRequest;

	// Token: 0x0400154D RID: 5453
	private static PlayFabService g_instance;

	// Token: 0x020002EA RID: 746
	public enum LeaderboardStart
	{
		// Token: 0x0400154F RID: 5455
		Top,
		// Token: 0x04001550 RID: 5456
		PlayerCentered
	}
}
