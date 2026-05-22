using System;

// Token: 0x020001FC RID: 508
public class EfficiencyTip : TextTip
{
	// Token: 0x060016EB RID: 5867 RVA: 0x00089C66 File Offset: 0x00087E66
	public EfficiencyTip(TipSystem tipSystem)
		: base(tipSystem, false, -1f)
	{
	}

	// Token: 0x17000652 RID: 1618
	// (get) Token: 0x060016EC RID: 5868 RVA: 0x0008A580 File Offset: 0x00088780
	public static Type Type
	{
		get
		{
			return typeof(EfficiencyTip);
		}
	}

	// Token: 0x17000653 RID: 1619
	// (get) Token: 0x060016ED RID: 5869 RVA: 0x0008A58C File Offset: 0x0008878C
	protected override LocalizedString Message
	{
		get
		{
			return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.TUTORIAL_EFFICIENCY_ONE);
		}
	}
}
