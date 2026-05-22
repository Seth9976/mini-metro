using System;

// Token: 0x02000218 RID: 536
public class SandboxEditStationTip : TextTip
{
	// Token: 0x06001761 RID: 5985 RVA: 0x0008CC01 File Offset: 0x0008AE01
	public SandboxEditStationTip(TipSystem tipSystem)
		: base(tipSystem, true, 4f)
	{
	}

	// Token: 0x17000677 RID: 1655
	// (get) Token: 0x06001762 RID: 5986 RVA: 0x0008CC10 File Offset: 0x0008AE10
	public static Type Type
	{
		get
		{
			return typeof(SandboxEditStationTip);
		}
	}

	// Token: 0x06001763 RID: 5987 RVA: 0x0008CC1C File Offset: 0x0008AE1C
	public override bool Show()
	{
		if (base.Show())
		{
			Profile.Instance.SetTipRequired(SandboxEditStationTip.Type, false);
			return true;
		}
		return false;
	}

	// Token: 0x17000678 RID: 1656
	// (get) Token: 0x06001764 RID: 5988 RVA: 0x0008CC39 File Offset: 0x0008AE39
	protected override LocalizedString Message
	{
		get
		{
			return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.SANDBOX_EDIT_STATION_TIP);
		}
	}

	// Token: 0x06001765 RID: 5989 RVA: 0x0008CC54 File Offset: 0x0008AE54
	protected override bool ShouldShow()
	{
		return Profile.Instance.IsTipRequired(SandboxEditStationTip.Type);
	}
}
