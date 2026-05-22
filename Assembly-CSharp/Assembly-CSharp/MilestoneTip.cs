using System;

// Token: 0x0200020D RID: 525
public class MilestoneTip : TextTip
{
	// Token: 0x06001735 RID: 5941 RVA: 0x00089C66 File Offset: 0x00087E66
	public MilestoneTip(TipSystem tipSystem)
		: base(tipSystem, false, -1f)
	{
	}

	// Token: 0x17000663 RID: 1635
	// (get) Token: 0x06001736 RID: 5942 RVA: 0x0008C2CD File Offset: 0x0008A4CD
	public static Type Type
	{
		get
		{
			return typeof(MilestoneTip);
		}
	}

	// Token: 0x17000664 RID: 1636
	// (get) Token: 0x06001737 RID: 5943 RVA: 0x0008C2D9 File Offset: 0x0008A4D9
	protected override LocalizedString Message
	{
		get
		{
			return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.TUTORIAL_EFFICIENCY_TWO);
		}
	}
}
