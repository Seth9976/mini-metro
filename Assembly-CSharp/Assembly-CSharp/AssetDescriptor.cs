using System;
using UI;

// Token: 0x020001AF RID: 431
public class AssetDescriptor : FContainer
{
	// Token: 0x060013A1 RID: 5025 RVA: 0x00074BB4 File Offset: 0x00072DB4
	public AssetDescriptor(City city, AssetType type, bool includeDescription, int count = 1)
	{
		this.city = city;
		this.type = type;
		this.count = count;
		float num = 0f;
		StringKey titleKey = this.GetTitleKey(count);
		this.titleLabel = new Label(city.Theme, titleKey, AssetDescriptor.TitleFont, global::UI.Constants.BLACK, TextJustification.Center, AssetDescriptor.LabelWidth, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
		string text;
		if (city.Definition.IsUgc && city.Definition.CustomAssetTitles != null && city.Definition.CustomAssetTitles.ContainsKey(type) && city.Definition.CustomAssetTitles.TryGetValue(type, out text) && text != null)
		{
			LocalizedString localizedString = new LocalizedString(LocaleDatabase.Instance.CurrentLocale, text);
			this.titleLabel = new Label(city.Theme, localizedString, AssetDescriptor.TitleFont, global::UI.Constants.BLACK, TextJustification.Center, AssetDescriptor.LabelWidth, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
		}
		this.titleLabel.anchorY = 1f;
		float lineHeight = this.titleLabel.font.lineHeight;
		num -= lineHeight * 0.5f;
		this.titleLabel.y = num;
		num -= this.titleLabel.textRect.height + lineHeight * 0.2f;
		this.AddChild(this.titleLabel);
		if (includeDescription || (city.Definition.IsUgc && city.Definition.CustomAssetForceDescription != null && city.Definition.CustomAssetForceDescription.Contains(type)))
		{
			StringKey descriptionKey = this.GetDescriptionKey();
			this.descriptionLabel = new Label(city.Theme, descriptionKey, FontDatabase.UseBigFonts ? AssetDescriptor.DescriptionFontBig : AssetDescriptor.DescriptionFont, global::UI.Constants.BLACK, TextJustification.Left, AssetDescriptor.LabelWidth, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
			string text2;
			if (city.Definition.IsUgc && city.Definition.CustomAssetDescriptions != null && city.Definition.CustomAssetDescriptions.ContainsKey(type) && city.Definition.CustomAssetDescriptions.TryGetValue(type, out text2) && text2 != null)
			{
				LocalizedString localizedString2 = new LocalizedString(LocaleDatabase.Instance.CurrentLocale, text2);
				this.descriptionLabel = new Label(city.Theme, localizedString2, (!FontDatabase.UseBigFonts) ? AssetDescriptor.DescriptionFont : AssetDescriptor.DescriptionFontBig, global::UI.Constants.BLACK, TextJustification.Left, AssetDescriptor.LabelWidth, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
			}
			this.descriptionLabel.anchorY = 1f;
			this.descriptionLabel.y = num;
			this.AddChild(this.descriptionLabel);
		}
	}

	// Token: 0x1700059D RID: 1437
	// (get) Token: 0x060013A2 RID: 5026 RVA: 0x00074E83 File Offset: 0x00073083
	public AssetType Type
	{
		get
		{
			return this.type;
		}
	}

	// Token: 0x060013A3 RID: 5027 RVA: 0x00074E8C File Offset: 0x0007308C
	public void HandleLocaleChanged(Locale newLocale)
	{
		if (this.titleLabel != null)
		{
			LocalizedString @string = newLocale.GetString(this.GetTitleKey(this.count));
			this.titleLabel.font = AssetDescriptor.TitleFont.GetFFont(@string.locale);
			this.titleLabel.SetText(@string);
		}
		if (this.descriptionLabel != null)
		{
			LocalizedString string2 = newLocale.GetString(this.GetDescriptionKey());
			this.descriptionLabel.font = AssetDescriptor.DescriptionFont.GetFFont(string2.locale);
			this.descriptionLabel.SetText(string2);
		}
	}

	// Token: 0x060013A4 RID: 5028 RVA: 0x00074F24 File Offset: 0x00073124
	private StringKey GetTitleKey(int count)
	{
		StringKey stringKey = new StringKey(StringId.ROUTE_UPGRADE_TITLE, null);
		switch (this.type)
		{
		case AssetType.Locomotive:
			stringKey = new StringKey(StringId.LOCOMOTIVE_UPGRADE_TITLE, count, null);
			break;
		case AssetType.Shinkansen:
			stringKey = new StringKey(StringId.SHINKANSEN_UPGRADE_TITLE, count, null);
			break;
		case AssetType.Tram:
			stringKey = new StringKey(StringId.TRAM_UPGRADE_TITLE, count, null);
			break;
		case AssetType.Ferry:
			stringKey = new StringKey(StringId.FERRY_UPGRADE_TITLE, count, null);
			break;
		case AssetType.Carriage:
			stringKey = new StringKey(StringId.CARRIAGE_UPGRADE_TITLE, null);
			break;
		case AssetType.Crossing:
			if (this.city.Definition.CrossingStyle == CrossingStyle.Bridge)
			{
				stringKey = new StringKey(StringId.BRIDGE_UPGRADE_TITLE, count, null);
			}
			else
			{
				stringKey = new StringKey(StringId.TUNNEL_UPGRADE_TITLE, count, null);
			}
			break;
		case AssetType.Interchange:
			stringKey = new StringKey(StringId.INTERCHANGE_UPGRADE_TITLE, null);
			break;
		}
		return stringKey;
	}

	// Token: 0x060013A5 RID: 5029 RVA: 0x00075000 File Offset: 0x00073200
	private StringKey GetDescriptionKey()
	{
		StringKey stringKey = new StringKey(StringId.ROUTE_UPGRADE_DESCRIPTION, null);
		switch (this.type)
		{
		case AssetType.Locomotive:
			stringKey = new StringKey(StringId.LOCOMOTIVE_UPGRADE_DESCRIPTION, null);
			break;
		case AssetType.Shinkansen:
			stringKey = new StringKey(StringId.SHINKANSEN_UPGRADE_DESCRIPTION, null);
			break;
		case AssetType.Tram:
			stringKey = new StringKey(StringId.TRAM_UPGRADE_DESCRIPTION, null);
			break;
		case AssetType.Ferry:
			stringKey = new StringKey(StringId.FERRY_UPGRADE_DESCRIPTION, null);
			break;
		case AssetType.Carriage:
			stringKey = new StringKey(StringId.CARRIAGE_UPGRADE_DESCRIPTION, null);
			break;
		case AssetType.Crossing:
			stringKey = new StringKey(StringId.CROSSING_UPGRADE_DESCRIPTION, null);
			break;
		case AssetType.Interchange:
			stringKey = new StringKey(StringId.INTERCHANGE_UPGRADE_DESCRIPTION, null);
			break;
		}
		return stringKey;
	}

	// Token: 0x04000B98 RID: 2968
	private City city;

	// Token: 0x04000B99 RID: 2969
	private AssetType type;

	// Token: 0x04000B9A RID: 2970
	private int count;

	// Token: 0x04000B9B RID: 2971
	private Label titleLabel;

	// Token: 0x04000B9C RID: 2972
	private Label descriptionLabel;

	// Token: 0x04000B9D RID: 2973
	private static DeviceVariable<Font> TitleFont = new DeviceVariable<Font>(new Font[]
	{
		FontDatabase.Helvetica30Bold,
		FontDatabase.Helvetica40Bold
	});

	// Token: 0x04000B9E RID: 2974
	private static DeviceVariable<Font> DescriptionFont = new DeviceVariable<Font>(new Font[]
	{
		FontDatabase.Helvetica18,
		FontDatabase.Helvetica18
	});

	// Token: 0x04000B9F RID: 2975
	private static Font DescriptionFontBig = FontDatabase.Helvetica22;

	// Token: 0x04000BA0 RID: 2976
	private static DeviceVariable<float> LabelWidth = new DeviceVariable<float>(new float[] { 180f, 230f });
}
