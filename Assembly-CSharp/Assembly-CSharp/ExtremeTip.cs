using System;

// Token: 0x02000207 RID: 519
public class ExtremeTip : TextTip
{
	// Token: 0x0600171D RID: 5917 RVA: 0x00089C66 File Offset: 0x00087E66
	public ExtremeTip(TipSystem tipSystem)
		: base(tipSystem, false, -1f)
	{
	}

	// Token: 0x1700065C RID: 1628
	// (get) Token: 0x0600171E RID: 5918 RVA: 0x0008BC08 File Offset: 0x00089E08
	public static Type Type
	{
		get
		{
			return typeof(ExtremeTip);
		}
	}

	// Token: 0x1700065D RID: 1629
	// (get) Token: 0x0600171F RID: 5919 RVA: 0x0008A53E File Offset: 0x0008873E
	protected override LocalizedString Message
	{
		get
		{
			return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.TUTORIAL_EXTREME);
		}
	}
}
