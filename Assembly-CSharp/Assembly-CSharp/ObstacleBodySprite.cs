using System;

// Token: 0x0200012F RID: 303
public class ObstacleBodySprite : FContainer
{
	// Token: 0x06000CE8 RID: 3304 RVA: 0x0004C300 File Offset: 0x0004A500
	public ObstacleBodySprite(City city, FGeo geo, bool isInverted, CircadianColor overrideColor = null, bool isEdgeColored = false)
	{
		int num = (isEdgeColored ? Main.Instance.Scene.CustomObstacleEdgePartitionId : Main.Instance.Scene.ObstaclePartitionId);
		this.sprite = new FGeoSprite(geo, city.IsPreview ? Main.Instance.Scene.PreviewObstaclePartitionId : num, city.Layer, (city.Layer == 1) ? FShader.AlphaFringeMasked : null, city.IsPreview ? city.Definition.Order : (-1), null);
		if (overrideColor != null)
		{
			this.overrideColor = overrideColor;
			this.sprite.color = overrideColor;
		}
		else
		{
			this.overrideColor = null;
			this.sprite.color = (isInverted ? city.Theme.BackgroundColor : city.Theme.WaterColor.InternalColor);
		}
		this.AddChild(this.sprite);
		city.CityLayer.ObstacleLayer.AddChild(this);
	}

	// Token: 0x06000CE9 RID: 3305 RVA: 0x0004C405 File Offset: 0x0004A605
	public void Release()
	{
		base.RemoveFromContainer();
	}

	// Token: 0x06000CEA RID: 3306 RVA: 0x0004C410 File Offset: 0x0004A610
	public void HandleThemeChanged(City city, bool isInverted)
	{
		Go.killAllTweensWithTarget(this.sprite);
		if (this.overrideColor != null)
		{
			Go.to(this.sprite, Constants.THEME_TWEEN_DURATION, new GoTweenConfig().color32Prop("color", this.overrideColor, false).setEaseType(Constants.THEME_TWEEN_EASE_TYPE));
			return;
		}
		Go.to(this.sprite, Constants.THEME_TWEEN_DURATION, new GoTweenConfig().color32Prop("color", isInverted ? city.Theme.BackgroundColor : city.Theme.WaterColor.InternalColor, false).setEaseType(Constants.THEME_TWEEN_EASE_TYPE));
	}

	// Token: 0x040006D6 RID: 1750
	private FGeoSprite sprite;

	// Token: 0x040006D7 RID: 1751
	private CircadianColor overrideColor;
}
