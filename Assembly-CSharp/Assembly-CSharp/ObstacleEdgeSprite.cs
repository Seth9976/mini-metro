using System;

// Token: 0x02000130 RID: 304
public class ObstacleEdgeSprite : FContainer
{
	// Token: 0x06000CEB RID: 3307 RVA: 0x0004C4BC File Offset: 0x0004A6BC
	public ObstacleEdgeSprite(City city, FGeo geo, CircadianColor overrideColor = null)
	{
		int num = ((overrideColor == null) ? Main.Instance.Scene.ObstaclePartitionId : Main.Instance.Scene.CustomObstacleEdgePartitionId);
		this.sprite = new FGeoSprite(geo, city.IsPreview ? Main.Instance.Scene.PreviewObstaclePartitionId : num, city.Layer, (city.Layer == 1) ? FShader.AlphaFringeMasked : null, city.IsPreview ? city.Definition.Order : (-1), null);
		this.sprite.color = city.Theme.WaterColor.OutlineColor;
		if (this.sprite != null && overrideColor != null)
		{
			this.overrideColor = overrideColor;
			this.sprite.color = overrideColor;
		}
		this.AddChild(this.sprite);
		city.CityLayer.ObstacleLayer.AddChild(this);
	}

	// Token: 0x06000CEC RID: 3308 RVA: 0x0004C405 File Offset: 0x0004A605
	public void Release()
	{
		base.RemoveFromContainer();
	}

	// Token: 0x06000CED RID: 3309 RVA: 0x0004C5A8 File Offset: 0x0004A7A8
	public void HandleThemeChanged(City city, bool isInverted)
	{
		Go.killAllTweensWithTarget(this.sprite);
		if (this.overrideColor != null)
		{
			Go.to(this.sprite, Constants.THEME_TWEEN_DURATION, new GoTweenConfig().color32Prop("color", this.overrideColor, false).setEaseType(Constants.THEME_TWEEN_EASE_TYPE));
			return;
		}
		Go.to(this.sprite, Constants.THEME_TWEEN_DURATION, new GoTweenConfig().color32Prop("color", city.Theme.WaterColor.OutlineColor, false).setEaseType(Constants.THEME_TWEEN_EASE_TYPE));
	}

	// Token: 0x040006D8 RID: 1752
	private FGeoSprite sprite;

	// Token: 0x040006D9 RID: 1753
	private CircadianColor overrideColor;
}
