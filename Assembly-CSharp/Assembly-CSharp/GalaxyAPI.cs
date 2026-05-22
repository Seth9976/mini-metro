using System;
using System.Runtime.InteropServices;

// Token: 0x0200029F RID: 671
public class GalaxyAPI
{
	// Token: 0x06001D36 RID: 7478
	[DllImport("cgalaxy", CallingConvention = CallingConvention.Cdecl, EntryPoint = "galaxyInit")]
	public static extern int Init(string clientId, string clientSecret, IntPtr logDelegate);

	// Token: 0x06001D37 RID: 7479
	[DllImport("cgalaxy", CallingConvention = CallingConvention.Cdecl, EntryPoint = "galaxyUpdate")]
	public static extern int Update();

	// Token: 0x06001D38 RID: 7480
	[DllImport("cgalaxy", CallingConvention = CallingConvention.Cdecl, EntryPoint = "galaxyShutdown")]
	public static extern void Shutdown();

	// Token: 0x06001D39 RID: 7481
	[DllImport("cgalaxy", CallingConvention = CallingConvention.Cdecl, EntryPoint = "galaxySetRichPresence")]
	public static extern void SetRichPresence(string location);

	// Token: 0x06001D3A RID: 7482
	[DllImport("cgalaxy", CallingConvention = CallingConvention.Cdecl, EntryPoint = "galaxyGetAuthState")]
	public static extern int GetAuthState();

	// Token: 0x06001D3B RID: 7483
	[DllImport("cgalaxy", CallingConvention = CallingConvention.Cdecl, EntryPoint = "galaxyAreAchievementsReady")]
	public static extern int AreAchievementsReady();

	// Token: 0x06001D3C RID: 7484
	[DllImport("cgalaxy", CallingConvention = CallingConvention.Cdecl, EntryPoint = "galaxySetAchievement")]
	public static extern int SetAchievement(string achievementId);

	// Token: 0x06001D3D RID: 7485
	[DllImport("cgalaxy", CallingConvention = CallingConvention.Cdecl, EntryPoint = "galaxyIsAchievementRequestFinished")]
	public static extern int IsAchievementRequestFinished();

	// Token: 0x06001D3E RID: 7486
	[DllImport("cgalaxy", CallingConvention = CallingConvention.Cdecl, EntryPoint = "galaxyGetAchievement")]
	public static extern int GetAchievement(string achievementId);

	// Token: 0x06001D3F RID: 7487
	[DllImport("cgalaxy", CallingConvention = CallingConvention.Cdecl, EntryPoint = "galaxyAreLeaderboardsReady")]
	public static extern int AreLeaderboardsReady();

	// Token: 0x06001D40 RID: 7488
	[DllImport("cgalaxy", CallingConvention = CallingConvention.Cdecl, EntryPoint = "galaxySetLeaderboardScore")]
	public static extern int SetLeaderboardScore(string leaderboardId, int score, int force);

	// Token: 0x06001D41 RID: 7489
	[DllImport("cgalaxy", CallingConvention = CallingConvention.Cdecl, EntryPoint = "galaxyRequestTopLeaderboardEntries")]
	public static extern int RequestTopLeaderboardEntries(string leaderboardId);

	// Token: 0x06001D42 RID: 7490
	[DllImport("cgalaxy", CallingConvention = CallingConvention.Cdecl, EntryPoint = "galaxyRequestLocalLeaderboardEntry")]
	public static extern int RequestLocalLeaderboardEntry(string leaderboardId);

	// Token: 0x06001D43 RID: 7491
	[DllImport("cgalaxy", CallingConvention = CallingConvention.Cdecl, EntryPoint = "galaxyRequestFriendsLeaderboardEntries")]
	public static extern int RequestFriendsLeaderboardEntries(string leaderboardId);

	// Token: 0x06001D44 RID: 7492
	[DllImport("cgalaxy", CallingConvention = CallingConvention.Cdecl, EntryPoint = "galaxyRequestSurroundingLeaderboardEntries")]
	public static extern int RequestSurroundingLeaderboardEntries(string leaderboardId);

	// Token: 0x06001D45 RID: 7493
	[DllImport("cgalaxy", CallingConvention = CallingConvention.Cdecl, EntryPoint = "galaxyGetLeaderboardEntryCount")]
	public static extern int GetLeaderboardEntryCount(string leaderboardId);

	// Token: 0x06001D46 RID: 7494
	[DllImport("cgalaxy", CallingConvention = CallingConvention.Cdecl, EntryPoint = "galaxyIsLeaderboardRequestFinished")]
	public static extern int IsLeaderboardRequestFinished();

	// Token: 0x06001D47 RID: 7495
	[DllImport("cgalaxy", CallingConvention = CallingConvention.Cdecl, EntryPoint = "galaxyGetRetrievedLeaderboardEntryCount")]
	public static extern int GetRetrievedLeaderboardEntryCount();

	// Token: 0x06001D48 RID: 7496
	[DllImport("cgalaxy", CallingConvention = CallingConvention.Cdecl, EntryPoint = "galaxyGetRetrievedLeaderboardEntry")]
	public static extern IntPtr GetRetrievedLeaderboardEntry(int entryIndex, ref int score, ref int rank, ref bool isLocal, ref bool isFriend);

	// Token: 0x06001D49 RID: 7497
	[DllImport("cgalaxy", CallingConvention = CallingConvention.Cdecl, EntryPoint = "galaxyCreateLeaderboard")]
	public static extern int CreateLeaderboard(string leaderboardId, string leaderboardName);

	// Token: 0x04001425 RID: 5157
	private const string dllName = "cgalaxy";

	// Token: 0x020002A0 RID: 672
	// (Invoke) Token: 0x06001D4C RID: 7500
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void LogDelegate(string message);
}
