using System;

// Token: 0x02000208 RID: 520
public class FAQTip : Tip
{
	// Token: 0x06001720 RID: 5920 RVA: 0x0000F230 File Offset: 0x0000D430
	public override bool Update(TimeInterval time)
	{
		return true;
	}

	// Token: 0x1700065E RID: 1630
	// (get) Token: 0x06001721 RID: 5921 RVA: 0x0008BC14 File Offset: 0x00089E14
	public static Type Type
	{
		get
		{
			return typeof(FAQTip);
		}
	}
}
