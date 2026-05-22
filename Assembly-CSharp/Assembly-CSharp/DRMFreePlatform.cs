using System;

// Token: 0x0200028F RID: 655
public class DRMFreePlatform : Platform
{
	// Token: 0x06001CA6 RID: 7334 RVA: 0x000C5F6D File Offset: 0x000C416D
	public override bool Start()
	{
		base.Id = "drmfree";
		base.HistogramPlatformId = "steam";
		base.LeaderboardState = PlatformLeaderboardState.NotSupported;
		return true;
	}

	// Token: 0x06001CA7 RID: 7335 RVA: 0x000C5F90 File Offset: 0x000C4190
	public override void Update()
	{
		if (!this.hasCheckedForNewVersion)
		{
			this.hasCheckedForNewVersion = true;
			if (DRMFreePlatform.updateToken != null)
			{
				string text = DRMFreePlatform.updateUrl;
				base.CheckForNewVersion(DRMFreePlatform.updateToken, text);
			}
		}
	}

	// Token: 0x17000758 RID: 1880
	// (get) Token: 0x06001CA8 RID: 7336 RVA: 0x00003D18 File Offset: 0x00001F18
	public override bool HasSocialLeaderboard
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000759 RID: 1881
	// (get) Token: 0x06001CA9 RID: 7337 RVA: 0x00003D18 File Offset: 0x00001F18
	public override bool HasPersistentLeaderboard
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700075A RID: 1882
	// (get) Token: 0x06001CAA RID: 7338 RVA: 0x00003D18 File Offset: 0x00001F18
	public override bool HasDailyLeaderboard
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06001CAB RID: 7339 RVA: 0x0000F230 File Offset: 0x0000D430
	public override bool SupportsUgc()
	{
		return true;
	}

	// Token: 0x040013F3 RID: 5107
	private bool hasCheckedForNewVersion;

	// Token: 0x040013F4 RID: 5108
	private static string updateUrl;

	// Token: 0x040013F5 RID: 5109
	private static string updateToken;
}
