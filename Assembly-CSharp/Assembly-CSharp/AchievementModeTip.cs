using System;

// Token: 0x020001EF RID: 495
public class AchievementModeTip : TextTip
{
	// Token: 0x060016BC RID: 5820 RVA: 0x00089C66 File Offset: 0x00087E66
	public AchievementModeTip(TipSystem tipSystem)
		: base(tipSystem, false, -1f)
	{
	}

	// Token: 0x1700063D RID: 1597
	// (get) Token: 0x060016BD RID: 5821 RVA: 0x00089C75 File Offset: 0x00087E75
	public static Type Type
	{
		get
		{
			return typeof(AchievementModeTip);
		}
	}

	// Token: 0x1700063E RID: 1598
	// (get) Token: 0x060016BE RID: 5822 RVA: 0x00089C81 File Offset: 0x00087E81
	protected override LocalizedString Message
	{
		get
		{
			return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.TUTORIAL_ACHIEVEMENT_MODE);
		}
	}
}
