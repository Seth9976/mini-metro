using System;

// Token: 0x02000210 RID: 528
public class NoLineTip : TextTip
{
	// Token: 0x0600173E RID: 5950 RVA: 0x00089C66 File Offset: 0x00087E66
	public NoLineTip(TipSystem tipSystem)
		: base(tipSystem, false, -1f)
	{
	}

	// Token: 0x17000669 RID: 1641
	// (get) Token: 0x0600173F RID: 5951 RVA: 0x0008C35E File Offset: 0x0008A55E
	public static Type Type
	{
		get
		{
			return typeof(NoCrossingTip);
		}
	}

	// Token: 0x1700066A RID: 1642
	// (get) Token: 0x06001740 RID: 5952 RVA: 0x0008C3B0 File Offset: 0x0008A5B0
	protected override LocalizedString Message
	{
		get
		{
			StringId stringId = ((base.City.LineCount < base.City.Definition.LineCount) ? StringId.LINES_MORE_TIP : StringId.LINES_TIP);
			return LocaleDatabase.Instance.CurrentLocale.GetString(stringId);
		}
	}
}
