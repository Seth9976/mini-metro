using System;

// Token: 0x02000215 RID: 533
public class SandboxAddStationTip : TextTip
{
	// Token: 0x06001752 RID: 5970 RVA: 0x0008CAC1 File Offset: 0x0008ACC1
	public SandboxAddStationTip(TipSystem tipSystem)
		: base(tipSystem, true, 2f)
	{
	}

	// Token: 0x17000671 RID: 1649
	// (get) Token: 0x06001753 RID: 5971 RVA: 0x0008CAD0 File Offset: 0x0008ACD0
	public static Type Type
	{
		get
		{
			return typeof(SandboxAddStationTip);
		}
	}

	// Token: 0x06001754 RID: 5972 RVA: 0x0008CADC File Offset: 0x0008ACDC
	public override bool Show()
	{
		if (base.Show())
		{
			Profile.Instance.SetTipRequired(SandboxAddStationTip.Type, false);
			return true;
		}
		return false;
	}

	// Token: 0x17000672 RID: 1650
	// (get) Token: 0x06001755 RID: 5973 RVA: 0x0008CAF9 File Offset: 0x0008ACF9
	protected override LocalizedString Message
	{
		get
		{
			return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.SANDBOX_ADD_STATION_TIP);
		}
	}

	// Token: 0x06001756 RID: 5974 RVA: 0x0008CB14 File Offset: 0x0008AD14
	protected override bool ShouldShow()
	{
		return Profile.Instance.IsTipRequired(SandboxAddStationTip.Type);
	}
}
