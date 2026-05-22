using System;
using System.Runtime.InteropServices;

// Token: 0x02000290 RID: 656
public class GameCenterAPI
{
	// Token: 0x06001CAD RID: 7341 RVA: 0x0000F230 File Offset: 0x0000D430
	private static int GCStart(IntPtr logDelegate, IntPtr focusChangeDelegate, int autoAuthenticate, int useRecurringLeaderboards)
	{
		return 1;
	}

	// Token: 0x06001CAE RID: 7342 RVA: 0x0000F230 File Offset: 0x0000D430
	private static int GCAuthenticate()
	{
		return 1;
	}

	// Token: 0x06001CAF RID: 7343 RVA: 0x00003D18 File Offset: 0x00001F18
	private static int GCHasAttemptedAuthentication()
	{
		return 0;
	}

	// Token: 0x06001CB0 RID: 7344 RVA: 0x0000F230 File Offset: 0x0000D430
	private static int GCCanAuthenticate()
	{
		return 1;
	}

	// Token: 0x06001CB1 RID: 7345 RVA: 0x0000F230 File Offset: 0x0000D430
	private static int GCIsAuthenticated()
	{
		return 1;
	}

	// Token: 0x06001CB2 RID: 7346 RVA: 0x0000F230 File Offset: 0x0000D430
	private static int GCAreAchievementsReady()
	{
		return 1;
	}

	// Token: 0x06001CB3 RID: 7347 RVA: 0x0000F230 File Offset: 0x0000D430
	private static int GCAreLeaderboardsReady()
	{
		return 1;
	}

	// Token: 0x06001CB4 RID: 7348 RVA: 0x0000F230 File Offset: 0x0000D430
	private static int GCSetAchievement(string achievementId, int showBanner)
	{
		return 1;
	}

	// Token: 0x06001CB5 RID: 7349 RVA: 0x0000F230 File Offset: 0x0000D430
	private static int GCIsAchievementRequestFinished()
	{
		return 1;
	}

	// Token: 0x06001CB6 RID: 7350 RVA: 0x0000F230 File Offset: 0x0000D430
	private static int GCGetAchievement(string achievementId)
	{
		return 1;
	}

	// Token: 0x06001CB7 RID: 7351 RVA: 0x0000F230 File Offset: 0x0000D430
	private static int GCSetLeaderboardScore(string leaderboardId, int score, int time)
	{
		return 1;
	}

	// Token: 0x06001CB8 RID: 7352 RVA: 0x0000F230 File Offset: 0x0000D430
	private static int GCRequestTopLeaderboardEntries(string leaderboardId, int weekOnly)
	{
		return 1;
	}

	// Token: 0x06001CB9 RID: 7353 RVA: 0x0000F230 File Offset: 0x0000D430
	private static int GCRequestFriendsLeaderboardEntries(string leaderboardId, int weekOnly)
	{
		return 1;
	}

	// Token: 0x06001CBA RID: 7354 RVA: 0x0000F230 File Offset: 0x0000D430
	private static int GCRequestSurroundingLeaderboardEntries(string leaderboardId, long playerRank, int weekOnly)
	{
		return 1;
	}

	// Token: 0x06001CBB RID: 7355 RVA: 0x0000F230 File Offset: 0x0000D430
	private static int GCRequestLocalLeaderboardEntry(string leaderboardId, int weekOnly)
	{
		return 1;
	}

	// Token: 0x06001CBC RID: 7356 RVA: 0x00003D18 File Offset: 0x00001F18
	private static int GCGetLeaderboardEntryCount(string leaderboardId)
	{
		return 0;
	}

	// Token: 0x06001CBD RID: 7357 RVA: 0x0000F230 File Offset: 0x0000D430
	private static int GCIsLeaderboardRequestFinished()
	{
		return 1;
	}

	// Token: 0x06001CBE RID: 7358 RVA: 0x00003D18 File Offset: 0x00001F18
	private static int GCGetRetrievedLeaderboardEntryCount()
	{
		return 0;
	}

	// Token: 0x06001CBF RID: 7359 RVA: 0x00003D18 File Offset: 0x00001F18
	private static int GCGetRetrievedLeaderboardEntry(int entryIndex, ref IntPtr id, ref IntPtr name, ref int score, ref long rank, ref int context, ref int isLocal, ref int isFriend)
	{
		return 0;
	}

	// Token: 0x06001CC0 RID: 7360 RVA: 0x0000F230 File Offset: 0x0000D430
	private static int GCShowAchievementsView()
	{
		return 1;
	}

	// Token: 0x06001CC1 RID: 7361 RVA: 0x00003D18 File Offset: 0x00001F18
	private static int GCSupportsRecurringLeaderboards()
	{
		return 0;
	}

	// Token: 0x06001CC2 RID: 7362 RVA: 0x000C5FC5 File Offset: 0x000C41C5
	public static bool Start(IntPtr logDelegate, IntPtr focusChangeDelegate, bool autoAuthenticate, bool useRecurringLeaderboards)
	{
		return GameCenterAPI.GCStart(logDelegate, focusChangeDelegate, autoAuthenticate ? 1 : 0, useRecurringLeaderboards ? 1 : 0) != 0;
	}

	// Token: 0x06001CC3 RID: 7363 RVA: 0x000C5FDF File Offset: 0x000C41DF
	public static bool Authenticate()
	{
		return GameCenterAPI.GCAuthenticate() != 0;
	}

	// Token: 0x06001CC4 RID: 7364 RVA: 0x000C5FE9 File Offset: 0x000C41E9
	public static bool HasAttemptedAuthentication()
	{
		return GameCenterAPI.GCHasAttemptedAuthentication() != 0;
	}

	// Token: 0x06001CC5 RID: 7365 RVA: 0x000C5FF3 File Offset: 0x000C41F3
	public static bool CanAuthenticate()
	{
		return GameCenterAPI.GCCanAuthenticate() != 0;
	}

	// Token: 0x06001CC6 RID: 7366 RVA: 0x000C5FFD File Offset: 0x000C41FD
	public static bool IsAuthenticated()
	{
		return GameCenterAPI.GCIsAuthenticated() != 0;
	}

	// Token: 0x06001CC7 RID: 7367 RVA: 0x000C6007 File Offset: 0x000C4207
	public static bool AreAchievementsReady()
	{
		return GameCenterAPI.GCAreAchievementsReady() != 0;
	}

	// Token: 0x06001CC8 RID: 7368 RVA: 0x000C6011 File Offset: 0x000C4211
	public static bool AreLeaderboardsReady()
	{
		return GameCenterAPI.GCAreLeaderboardsReady() != 0;
	}

	// Token: 0x06001CC9 RID: 7369 RVA: 0x000C601B File Offset: 0x000C421B
	public static bool SetAchievement(string achievementId, bool showBanner)
	{
		return GameCenterAPI.GCSetAchievement(achievementId, showBanner ? 1 : 0) != 0;
	}

	// Token: 0x06001CCA RID: 7370 RVA: 0x000C602D File Offset: 0x000C422D
	public static bool IsAchievementRequestFinished()
	{
		return GameCenterAPI.GCIsAchievementRequestFinished() != 0;
	}

	// Token: 0x06001CCB RID: 7371 RVA: 0x000C6037 File Offset: 0x000C4237
	public static bool GetAchievement(string achievementId)
	{
		return GameCenterAPI.GCGetAchievement(achievementId) != 0;
	}

	// Token: 0x06001CCC RID: 7372 RVA: 0x000C6042 File Offset: 0x000C4242
	public static bool SetLeaderboardScore(string leaderboardId, int score, int time)
	{
		return GameCenterAPI.GCSetLeaderboardScore(leaderboardId, score, time) != 0;
	}

	// Token: 0x06001CCD RID: 7373 RVA: 0x000C604F File Offset: 0x000C424F
	public static bool RequestTopLeaderboardEntries(string leaderboardId, bool weekOnly)
	{
		return GameCenterAPI.GCRequestTopLeaderboardEntries(leaderboardId, weekOnly ? 1 : 0) != 0;
	}

	// Token: 0x06001CCE RID: 7374 RVA: 0x000C6061 File Offset: 0x000C4261
	public static bool RequestFriendsLeaderboardEntries(string leaderboardId, bool weekOnly)
	{
		return GameCenterAPI.GCRequestFriendsLeaderboardEntries(leaderboardId, weekOnly ? 1 : 0) != 0;
	}

	// Token: 0x06001CCF RID: 7375 RVA: 0x000C6073 File Offset: 0x000C4273
	public static bool RequestSurroundingLeaderboardEntries(string leaderboardId, long playerRank, bool weekOnly)
	{
		return GameCenterAPI.GCRequestSurroundingLeaderboardEntries(leaderboardId, playerRank, weekOnly ? 1 : 0) != 0;
	}

	// Token: 0x06001CD0 RID: 7376 RVA: 0x000C6086 File Offset: 0x000C4286
	public static int GetLeaderboardEntryCount(string leaderboardId)
	{
		return GameCenterAPI.GCGetLeaderboardEntryCount(leaderboardId);
	}

	// Token: 0x06001CD1 RID: 7377 RVA: 0x000C608E File Offset: 0x000C428E
	public static bool IsLeaderboardRequestFinished()
	{
		return GameCenterAPI.GCIsLeaderboardRequestFinished() != 0;
	}

	// Token: 0x06001CD2 RID: 7378 RVA: 0x000C6098 File Offset: 0x000C4298
	public static int GetRetrievedLeaderboardEntryCount()
	{
		return GameCenterAPI.GCGetRetrievedLeaderboardEntryCount();
	}

	// Token: 0x06001CD3 RID: 7379 RVA: 0x000C60A0 File Offset: 0x000C42A0
	public static bool GetRetrievedLeaderboardEntry(int entryIndex, ref IntPtr id, ref IntPtr name, ref int score, ref long rank, ref int context, out bool isLocal, out bool isFriend)
	{
		int num = 0;
		int num2 = 0;
		int num3 = GameCenterAPI.GCGetRetrievedLeaderboardEntry(entryIndex, ref id, ref name, ref score, ref rank, ref context, ref num, ref num2);
		isLocal = num != 0;
		isFriend = num2 != 0;
		return num3 != 0;
	}

	// Token: 0x06001CD4 RID: 7380 RVA: 0x000C60D3 File Offset: 0x000C42D3
	public static bool ShowAchievementsView()
	{
		return GameCenterAPI.GCShowAchievementsView() != 0;
	}

	// Token: 0x06001CD5 RID: 7381 RVA: 0x000C60DD File Offset: 0x000C42DD
	public static bool SupportsRecurringLeaderboards()
	{
		return GameCenterAPI.GCSupportsRecurringLeaderboards() != 0;
	}

	// Token: 0x02000291 RID: 657
	// (Invoke) Token: 0x06001CD8 RID: 7384
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void LogDelegate(string logMessage);

	// Token: 0x02000292 RID: 658
	// (Invoke) Token: 0x06001CDC RID: 7388
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void FocusChangedDelegate(bool gameCenterHasFocus);
}
