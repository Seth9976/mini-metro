using System;

// Token: 0x0200020F RID: 527
public class NoCrossingTip : TextTip
{
	// Token: 0x0600173B RID: 5947 RVA: 0x00089C66 File Offset: 0x00087E66
	public NoCrossingTip(TipSystem tipSystem)
		: base(tipSystem, false, -1f)
	{
	}

	// Token: 0x17000667 RID: 1639
	// (get) Token: 0x0600173C RID: 5948 RVA: 0x0008C35E File Offset: 0x0008A55E
	public static Type Type
	{
		get
		{
			return typeof(NoCrossingTip);
		}
	}

	// Token: 0x17000668 RID: 1640
	// (get) Token: 0x0600173D RID: 5949 RVA: 0x0008C36C File Offset: 0x0008A56C
	protected override LocalizedString Message
	{
		get
		{
			StringId stringId = ((base.City.Definition.CrossingStyle == CrossingStyle.Tunnel) ? StringId.TUNNELS_TIP : StringId.BRIDGES_TIP);
			return LocaleDatabase.Instance.CurrentLocale.GetString(stringId);
		}
	}
}
