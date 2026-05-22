using System;

// Token: 0x02000217 RID: 535
public class SandboxEditLineTip : TextTip
{
	// Token: 0x0600175C RID: 5980 RVA: 0x0008CB9D File Offset: 0x0008AD9D
	public SandboxEditLineTip(TipSystem tipSystem)
		: base(tipSystem, true, 5f)
	{
	}

	// Token: 0x17000675 RID: 1653
	// (get) Token: 0x0600175D RID: 5981 RVA: 0x0008CBAC File Offset: 0x0008ADAC
	public static Type Type
	{
		get
		{
			return typeof(SandboxEditLineTip);
		}
	}

	// Token: 0x0600175E RID: 5982 RVA: 0x0008CBB8 File Offset: 0x0008ADB8
	public override bool Show()
	{
		if (base.Show())
		{
			Profile.Instance.SetTipRequired(SandboxEditLineTip.Type, false);
			return true;
		}
		return false;
	}

	// Token: 0x17000676 RID: 1654
	// (get) Token: 0x0600175F RID: 5983 RVA: 0x0008CBD5 File Offset: 0x0008ADD5
	protected override LocalizedString Message
	{
		get
		{
			return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.SANDBOX_EDIT_LINE_TIP);
		}
	}

	// Token: 0x06001760 RID: 5984 RVA: 0x0008CBF0 File Offset: 0x0008ADF0
	protected override bool ShouldShow()
	{
		return Profile.Instance.IsTipRequired(SandboxEditLineTip.Type);
	}
}
