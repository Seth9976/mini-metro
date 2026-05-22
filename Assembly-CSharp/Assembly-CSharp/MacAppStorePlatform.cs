using System;

// Token: 0x020002D6 RID: 726
public class MacAppStorePlatform : DRMFreePlatform
{
	// Token: 0x17000799 RID: 1945
	// (get) Token: 0x06001EAF RID: 7855 RVA: 0x000CCBE1 File Offset: 0x000CADE1
	public override LocalizedString ScreenshotMessage
	{
		get
		{
			return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.SCREENSHOT_SAVED_TO_PICTURES);
		}
	}

	// Token: 0x1700079A RID: 1946
	// (get) Token: 0x06001EB0 RID: 7856 RVA: 0x000CCBFC File Offset: 0x000CADFC
	public override LocalizedString GIFMessage
	{
		get
		{
			return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.ANIMATED_GIF_SAVED_TO_PICTURES);
		}
	}

	// Token: 0x1700079B RID: 1947
	// (get) Token: 0x06001EB1 RID: 7857 RVA: 0x0000F230 File Offset: 0x0000D430
	public override bool HasGameCenterChallenges
	{
		get
		{
			return true;
		}
	}
}
