using System;

// Token: 0x020001EE RID: 494
public class AchievementModeIconTip : Tip
{
	// Token: 0x060016B9 RID: 5817 RVA: 0x0000F230 File Offset: 0x0000D430
	public override bool Update(TimeInterval time)
	{
		return true;
	}

	// Token: 0x1700063C RID: 1596
	// (get) Token: 0x060016BA RID: 5818 RVA: 0x00089C52 File Offset: 0x00087E52
	public static Type Type
	{
		get
		{
			return typeof(AchievementModeIconTip);
		}
	}
}
