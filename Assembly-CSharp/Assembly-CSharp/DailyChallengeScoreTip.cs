using System;

// Token: 0x020001F8 RID: 504
public class DailyChallengeScoreTip : TextTip
{
	// Token: 0x060016DF RID: 5855 RVA: 0x00089C66 File Offset: 0x00087E66
	public DailyChallengeScoreTip(TipSystem tipSystem)
		: base(tipSystem, false, -1f)
	{
	}

	// Token: 0x1700064A RID: 1610
	// (get) Token: 0x060016E0 RID: 5856 RVA: 0x0008A4E4 File Offset: 0x000886E4
	public static Type Type
	{
		get
		{
			return typeof(DailyChallengeScoreTip);
		}
	}

	// Token: 0x1700064B RID: 1611
	// (get) Token: 0x060016E1 RID: 5857 RVA: 0x0008A4F0 File Offset: 0x000886F0
	protected override LocalizedString Message
	{
		get
		{
			return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.TUTORIAL_DAILY_CHALLENGE_TWO);
		}
	}
}
