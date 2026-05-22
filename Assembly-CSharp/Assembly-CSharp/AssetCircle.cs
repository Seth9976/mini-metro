using System;
using UI;
using UnityEngine;

// Token: 0x020001AE RID: 430
public class AssetCircle : FContainer
{
	// Token: 0x0600139D RID: 5021 RVA: 0x00074928 File Offset: 0x00072B28
	public AssetCircle(City city, AssetType type, int count = 1, float size = -1f, bool useNaturalColour = false)
	{
		this.type = type;
		if (size <= 0f)
		{
			size = AssetCircle.Size * 0.5f;
		}
		Color32 color = global::UI.Constants.BLACK.GetColor(city.Theme);
		if (useNaturalColour && Asset.IsPassive(type))
		{
			color = city.Theme.UiGreyColor;
		}
		this.circle = new FInstancedGeoSprite(GeoFactory.Instance.UnitCircleLarge, Main.Instance.Scene.MenuGeoPartitionId, 1, FInstancedGeoShader.Standard);
		this.circle.scale = size;
		this.circle.color = color;
		this.AddChild(this.circle);
		AssetType assetType = type;
		if (type == AssetType.Crossing && city.Definition.CrossingStyle == CrossingStyle.Bridge)
		{
			assetType = AssetType.Bridge;
		}
		FInstancedGeoSprite assetIcon = GeoFactory.Instance.GetAssetIcon(assetType, size, global::UI.Constants.WHITE.GetColor(city.Theme), Main.Instance.Scene.MenuDetailPartitionId, 1);
		if (assetIcon != null)
		{
			this.AddChild(assetIcon);
		}
		if (count > 1)
		{
			FLabel flabel = new FLabel(AssetCircle.TitleFont.GetFFont(LocaleDatabase.Instance.CurrentLocale), count.ToString(), TextDirection.LEFT_TO_RIGHT, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
			flabel.color = global::UI.Constants.BLACK.GetColor(city.Theme);
			flabel.x = AssetCircle.Size * 0.5f * 1.2727273f;
			flabel.y = flabel.x * 0.35714287f;
			this.AddChild(flabel);
		}
	}

	// Token: 0x0600139E RID: 5022 RVA: 0x00074AB0 File Offset: 0x00072CB0
	public void Pulse()
	{
		float scale = this.circle.scale;
		GoTweenConfig goTweenConfig = new GoTweenConfig();
		goTweenConfig.floatProp("scale", this.circle.scale * 1.2f, false);
		goTweenConfig.setEaseType(GoEaseType.BackOut);
		GoTweenConfig goTweenConfig2 = new GoTweenConfig();
		goTweenConfig2.floatProp("scale", scale, false);
		goTweenConfig2.setEaseType(GoEaseType.ElasticOut);
		GoTweenFlow goTweenFlow = new GoTweenFlow();
		goTweenFlow.insert(0f, new GoTween(this.circle, 0.25f, goTweenConfig, null));
		goTweenFlow.insert(0.25f, new GoTween(this.circle, 0.5f, goTweenConfig2, null));
		goTweenFlow.play();
	}

	// Token: 0x1700059C RID: 1436
	// (get) Token: 0x0600139F RID: 5023 RVA: 0x00074B59 File Offset: 0x00072D59
	public AssetType Type
	{
		get
		{
			return this.type;
		}
	}

	// Token: 0x04000B94 RID: 2964
	public AssetType type;

	// Token: 0x04000B95 RID: 2965
	private static DeviceVariable<float> Size = new DeviceVariable<float>(new float[] { 85f, 142f });

	// Token: 0x04000B96 RID: 2966
	private static DeviceVariable<global::Font> TitleFont = new DeviceVariable<global::Font>(new global::Font[]
	{
		FontDatabase.Helvetica30Bold,
		FontDatabase.Helvetica60Bold
	});

	// Token: 0x04000B97 RID: 2967
	private FInstancedGeoSprite circle;
}
