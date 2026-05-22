using System;

// Token: 0x020001F7 RID: 503
public class CustomTrainLimitTip : TextTip
{
	// Token: 0x060016DC RID: 5852 RVA: 0x0008A49B File Offset: 0x0008869B
	public CustomTrainLimitTip(TipSystem tipSystem, int lineIndex)
		: base(tipSystem, false, -1f)
	{
		this.game = tipSystem.Game;
		this.lineIndex = lineIndex;
	}

	// Token: 0x17000648 RID: 1608
	// (get) Token: 0x060016DD RID: 5853 RVA: 0x0008A4BD File Offset: 0x000886BD
	public static Type Type
	{
		get
		{
			return typeof(CustomTrainLimitTip);
		}
	}

	// Token: 0x17000649 RID: 1609
	// (get) Token: 0x060016DE RID: 5854 RVA: 0x0008A4C9 File Offset: 0x000886C9
	protected override LocalizedString Message
	{
		get
		{
			return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.UGC_EXTENSION_TRAIN_LIMIT);
		}
	}

	// Token: 0x04000D9A RID: 3482
	private Game game;

	// Token: 0x04000D9B RID: 3483
	private int lineIndex;
}
