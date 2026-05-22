using System;

// Token: 0x02000212 RID: 530
public class PermanentLineTrainsTip : TextTip
{
	// Token: 0x06001744 RID: 5956 RVA: 0x0008C43E File Offset: 0x0008A63E
	public PermanentLineTrainsTip(TipSystem tipSystem)
		: base(tipSystem, false, -1f)
	{
		this.game = tipSystem.Game;
	}

	// Token: 0x1700066D RID: 1645
	// (get) Token: 0x06001745 RID: 5957 RVA: 0x0008C459 File Offset: 0x0008A659
	public static Type Type
	{
		get
		{
			return typeof(PermanentLineTrainsTip);
		}
	}

	// Token: 0x1700066E RID: 1646
	// (get) Token: 0x06001746 RID: 5958 RVA: 0x0008C465 File Offset: 0x0008A665
	protected override LocalizedString Message
	{
		get
		{
			return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.UGC_EXTENSION_PERMANENT_LINE_NO_TRAINS);
		}
	}

	// Token: 0x04000DC9 RID: 3529
	private Game game;
}
