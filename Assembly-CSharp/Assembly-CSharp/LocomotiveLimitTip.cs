using System;

// Token: 0x0200020A RID: 522
public class LocomotiveLimitTip : TextTip
{
	// Token: 0x06001726 RID: 5926 RVA: 0x0008BC63 File Offset: 0x00089E63
	public LocomotiveLimitTip(TipSystem tipSystem)
		: base(tipSystem, false, -1f)
	{
		this.game = tipSystem.Game;
	}

	// Token: 0x17000660 RID: 1632
	// (get) Token: 0x06001727 RID: 5927 RVA: 0x0008BC7E File Offset: 0x00089E7E
	public static Type Type
	{
		get
		{
			return typeof(LocomotiveLimitTip);
		}
	}

	// Token: 0x17000661 RID: 1633
	// (get) Token: 0x06001728 RID: 5928 RVA: 0x0008BC8C File Offset: 0x00089E8C
	protected override LocalizedString Message
	{
		get
		{
			StringId stringId = StringId.TRAIN_COUNT_TIP_FOUR;
			if (this.game.City.DefaultMaxLocomotivesPerLine == 5)
			{
				stringId = StringId.TRAIN_COUNT_TIP_FIVE;
			}
			else if (this.game.City.DefaultMaxLocomotivesPerLine == 6 && this.game.Mode == GameMode.SANDBOX)
			{
				stringId = StringId.TRAIN_COUNT_TIP_SIX_SANDBOX;
			}
			else if (this.game.City.DefaultMaxLocomotivesPerLine == 6)
			{
				stringId = StringId.TRAIN_COUNT_TIP_SIX;
			}
			else if (this.game.City.DefaultMaxLocomotivesPerLine == 8 && this.game.Mode == GameMode.SANDBOX)
			{
				stringId = StringId.TRAIN_COUNT_TIP_EIGHT_SANDBOX;
			}
			return LocaleDatabase.Instance.CurrentLocale.GetString(stringId);
		}
	}

	// Token: 0x04000DBF RID: 3519
	private Game game;
}
