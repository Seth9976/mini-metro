using System;

// Token: 0x020001F6 RID: 502
public class CarriageLimitTip : TextTip
{
	// Token: 0x060016D9 RID: 5849 RVA: 0x00089C66 File Offset: 0x00087E66
	public CarriageLimitTip(TipSystem tipSystem)
		: base(tipSystem, false, -1f)
	{
	}

	// Token: 0x17000646 RID: 1606
	// (get) Token: 0x060016DA RID: 5850 RVA: 0x0008A474 File Offset: 0x00088674
	public static Type Type
	{
		get
		{
			return typeof(CarriageLimitTip);
		}
	}

	// Token: 0x17000647 RID: 1607
	// (get) Token: 0x060016DB RID: 5851 RVA: 0x0008A480 File Offset: 0x00088680
	protected override LocalizedString Message
	{
		get
		{
			return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.CARRIAGE_COUNT);
		}
	}
}
