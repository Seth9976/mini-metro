using System;

// Token: 0x0200020E RID: 526
public class NoCrossingsAllowedTip : TextTip
{
	// Token: 0x06001738 RID: 5944 RVA: 0x0008C2F4 File Offset: 0x0008A4F4
	public NoCrossingsAllowedTip(TipSystem tipSystem)
		: base(tipSystem, false, -1f)
	{
		this.game = tipSystem.Game;
	}

	// Token: 0x17000665 RID: 1637
	// (get) Token: 0x06001739 RID: 5945 RVA: 0x0008C30F File Offset: 0x0008A50F
	public static Type Type
	{
		get
		{
			return typeof(NoCrossingsAllowedTip);
		}
	}

	// Token: 0x17000666 RID: 1638
	// (get) Token: 0x0600173A RID: 5946 RVA: 0x0008C31C File Offset: 0x0008A51C
	protected override LocalizedString Message
	{
		get
		{
			StringId stringId = ((base.City.Definition.CrossingStyle == CrossingStyle.Tunnel) ? StringId.UGC_EXTENSION_TUNNEL_NOT_ALLOWED : StringId.UGC_EXTENSION_BRIDGE_NOT_ALLOWED);
			return LocaleDatabase.Instance.CurrentLocale.GetString(stringId);
		}
	}

	// Token: 0x04000DC7 RID: 3527
	private Game game;
}
