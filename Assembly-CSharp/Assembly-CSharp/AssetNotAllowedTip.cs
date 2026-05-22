using System;

// Token: 0x020001F2 RID: 498
public class AssetNotAllowedTip : TextTip
{
	// Token: 0x060016C9 RID: 5833 RVA: 0x00089E06 File Offset: 0x00088006
	public AssetNotAllowedTip(TipSystem tipSystem, AssetType asset)
		: base(tipSystem, false, -1f)
	{
		this.game = tipSystem.Game;
		this.asset = asset;
	}

	// Token: 0x17000642 RID: 1602
	// (get) Token: 0x060016CA RID: 5834 RVA: 0x00089E28 File Offset: 0x00088028
	public static Type Type
	{
		get
		{
			return typeof(AssetNotAllowedTip);
		}
	}

	// Token: 0x17000643 RID: 1603
	// (get) Token: 0x060016CB RID: 5835 RVA: 0x00089E34 File Offset: 0x00088034
	protected override LocalizedString Message
	{
		get
		{
			if (this.asset == AssetType.Locomotive)
			{
				return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.UGC_EXTENSION_LOCOMOTIVE_NOT_ALLOWED);
			}
			if (this.asset == AssetType.Shinkansen)
			{
				return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.UGC_EXTENSION_SHINKANSEN_NOT_ALLOWED);
			}
			if (this.asset == AssetType.Tram)
			{
				return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.UGC_EXTENSION_TRAM_NOT_ALLOWED);
			}
			if (this.asset == AssetType.Carriage)
			{
				return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.UGC_EXTENSION_CARRIAGE_NOT_ALLOWED);
			}
			return LocaleDatabase.Instance.CurrentLocale.GetString(StringId.UGC_EXTENSION_ASSET_NOT_ALLOWED);
		}
	}

	// Token: 0x04000D91 RID: 3473
	private Game game;

	// Token: 0x04000D92 RID: 3474
	private AssetType asset;
}
