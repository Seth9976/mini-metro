using System;

// Token: 0x020001FA RID: 506
public class DebugTip : TextTip
{
	// Token: 0x060016E5 RID: 5861 RVA: 0x00089C66 File Offset: 0x00087E66
	public DebugTip(TipSystem tipSystem)
		: base(tipSystem, false, -1f)
	{
	}

	// Token: 0x1700064E RID: 1614
	// (get) Token: 0x060016E6 RID: 5862 RVA: 0x0008A532 File Offset: 0x00088732
	public static Type Type
	{
		get
		{
			return typeof(DebugTip);
		}
	}

	// Token: 0x1700064F RID: 1615
	// (get) Token: 0x060016E7 RID: 5863 RVA: 0x0008A53E File Offset: 0x0008873E
	protected override LocalizedString Message
	{
		get
		{
			return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.TUTORIAL_EXTREME);
		}
	}
}
