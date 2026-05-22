using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AOT;
using Metro;

// Token: 0x020002DE RID: 734
public class OriginPlatform : DRMFreePlatform
{
	// Token: 0x06001EFA RID: 7930 RVA: 0x000CD93C File Offset: 0x000CBB3C
	public override bool Start()
	{
		base.Start();
		IntPtr intPtr = IntPtr.Zero;
		intPtr = Marshal.GetFunctionPointerForDelegate<OriginAPI.LogDelegate>(new OriginAPI.LogDelegate(OriginPlatform.Log));
		this.isRunning = OriginAPI.Startup(intPtr);
		if (!this.isRunning)
		{
			Debug.Log("Origin: Failed to initialise.");
			return false;
		}
		Debug.Log("Origin: Initialised.");
		return true;
	}

	// Token: 0x06001EFB RID: 7931 RVA: 0x000CD993 File Offset: 0x000CBB93
	public override void Stop()
	{
		base.Stop();
		if (this.isRunning)
		{
			OriginAPI.Shutdown();
			this.isRunning = false;
		}
	}

	// Token: 0x06001EFC RID: 7932 RVA: 0x000CD9B0 File Offset: 0x000CBBB0
	public override void Update()
	{
		base.Update();
		if (this.isRunning)
		{
			OriginAPI.Update();
			if (!this.hasSyncedProfile)
			{
				AchievementDatabase.Instance.CheckPlatformIsSupported("origin");
				base.SyncAchievements();
				this.hasSyncedProfile = true;
			}
			if (this.achievementsToComplete.Count > 0 && OriginAPI.IsAchievementRequestFinished())
			{
				int num = this.achievementsToComplete[0];
				this.achievementsToComplete.RemoveAt(0);
				Debug.Log("Origin: Completing achievement {0}.", new object[] { num });
				OriginAPI.CompleteAchievement(num);
			}
		}
	}

	// Token: 0x170007AE RID: 1966
	// (get) Token: 0x06001EFD RID: 7933 RVA: 0x000CDA44 File Offset: 0x000CBC44
	public override bool HasOverlay
	{
		get
		{
			return OriginAPI.IsIGOUp();
		}
	}

	// Token: 0x170007AF RID: 1967
	// (get) Token: 0x06001EFE RID: 7934 RVA: 0x000CDA4C File Offset: 0x000CBC4C
	public override string LocaleId
	{
		get
		{
			if (!this.isRunning)
			{
				return base.LocaleId;
			}
			string text = "";
			IntPtr language = OriginAPI.GetLanguage();
			if (language != IntPtr.Zero)
			{
				try
				{
					text = Marshal.PtrToStringAnsi(language);
				}
				catch
				{
					text = "";
				}
			}
			Locale locale = LocaleDatabase.Instance.MatchLocale(text);
			if (locale != null)
			{
				return locale.Id;
			}
			return this.DefaultLocaleId;
		}
	}

	// Token: 0x06001EFF RID: 7935 RVA: 0x000CDAC0 File Offset: 0x000CBCC0
	public override bool CompleteAchievement(Achievement achievement, bool showNotification)
	{
		int num;
		if (int.TryParse(achievement.Definition.GetIdForPlatform("origin"), out num))
		{
			this.achievementsToComplete.Add(num);
			return true;
		}
		return false;
	}

	// Token: 0x06001F00 RID: 7936 RVA: 0x000CDAF8 File Offset: 0x000CBCF8
	public override bool IsAchievementCompleted(AchievementDefinition achievement)
	{
		if (!this.isRunning)
		{
			return base.IsAchievementCompleted(achievement);
		}
		int num;
		return int.TryParse(achievement.GetIdForPlatform("origin"), out num) && OriginAPI.IsAchievementComplete(num);
	}

	// Token: 0x06001F01 RID: 7937 RVA: 0x000C6DA1 File Offset: 0x000C4FA1
	[MonoPInvokeCallback(typeof(OriginAPI.LogDelegate))]
	private static void Log(string message)
	{
		Debug.Log(message);
	}

	// Token: 0x04001516 RID: 5398
	private bool isRunning;

	// Token: 0x04001517 RID: 5399
	private bool hasSyncedProfile;

	// Token: 0x04001518 RID: 5400
	private List<int> achievementsToComplete = new List<int>();

	// Token: 0x04001519 RID: 5401
	private const string PlatformId = "origin";
}
