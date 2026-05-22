using System;

// Token: 0x02000211 RID: 529
public class PermanentLineTip : TextTip
{
	// Token: 0x06001741 RID: 5953 RVA: 0x0008C3FC File Offset: 0x0008A5FC
	public PermanentLineTip(TipSystem tipSystem)
		: base(tipSystem, false, -1f)
	{
		this.game = tipSystem.Game;
	}

	// Token: 0x1700066B RID: 1643
	// (get) Token: 0x06001742 RID: 5954 RVA: 0x0008C417 File Offset: 0x0008A617
	public static Type Type
	{
		get
		{
			return typeof(PermanentLineTip);
		}
	}

	// Token: 0x1700066C RID: 1644
	// (get) Token: 0x06001743 RID: 5955 RVA: 0x0008C423 File Offset: 0x0008A623
	protected override LocalizedString Message
	{
		get
		{
			return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.UGC_EXTENSION_PERMANENT_LINE);
		}
	}

	// Token: 0x04000DC8 RID: 3528
	private Game game;
}
