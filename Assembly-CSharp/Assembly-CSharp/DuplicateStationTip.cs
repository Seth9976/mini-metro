using System;

// Token: 0x020001FB RID: 507
public class DuplicateStationTip : TextTip
{
	// Token: 0x060016E8 RID: 5864 RVA: 0x00089C66 File Offset: 0x00087E66
	public DuplicateStationTip(TipSystem tipSystem)
		: base(tipSystem, false, -1f)
	{
	}

	// Token: 0x17000650 RID: 1616
	// (get) Token: 0x060016E9 RID: 5865 RVA: 0x0008A559 File Offset: 0x00088759
	public static Type Type
	{
		get
		{
			return typeof(DuplicateStationTip);
		}
	}

	// Token: 0x17000651 RID: 1617
	// (get) Token: 0x060016EA RID: 5866 RVA: 0x0008A565 File Offset: 0x00088765
	protected override LocalizedString Message
	{
		get
		{
			return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.DUPLICATE_STATION_TIP);
		}
	}
}
