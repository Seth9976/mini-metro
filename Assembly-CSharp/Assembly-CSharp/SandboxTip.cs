using System;

// Token: 0x02000219 RID: 537
public class SandboxTip : TextTip
{
	// Token: 0x06001766 RID: 5990 RVA: 0x0008CC65 File Offset: 0x0008AE65
	public SandboxTip(TipSystem tipSystem)
		: base(tipSystem, true, -1f)
	{
	}

	// Token: 0x17000679 RID: 1657
	// (get) Token: 0x06001767 RID: 5991 RVA: 0x0008CC74 File Offset: 0x0008AE74
	public static Type Type
	{
		get
		{
			return typeof(SandboxTip);
		}
	}

	// Token: 0x1700067A RID: 1658
	// (get) Token: 0x06001768 RID: 5992 RVA: 0x0008CC80 File Offset: 0x0008AE80
	protected override LocalizedString Message
	{
		get
		{
			return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.TUTORIAL_SANDBOX);
		}
	}
}
