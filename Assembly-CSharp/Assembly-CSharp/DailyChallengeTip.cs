using System;

// Token: 0x020001F9 RID: 505
public class DailyChallengeTip : TextTip
{
	// Token: 0x060016E2 RID: 5858 RVA: 0x00089C66 File Offset: 0x00087E66
	public DailyChallengeTip(TipSystem tipSystem)
		: base(tipSystem, false, -1f)
	{
	}

	// Token: 0x1700064C RID: 1612
	// (get) Token: 0x060016E3 RID: 5859 RVA: 0x0008A50B File Offset: 0x0008870B
	public static Type Type
	{
		get
		{
			return typeof(DailyChallengeTip);
		}
	}

	// Token: 0x1700064D RID: 1613
	// (get) Token: 0x060016E4 RID: 5860 RVA: 0x0008A517 File Offset: 0x00088717
	protected override LocalizedString Message
	{
		get
		{
			return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.TUTORIAL_DAILY_CHALLENGE_ONE);
		}
	}
}
