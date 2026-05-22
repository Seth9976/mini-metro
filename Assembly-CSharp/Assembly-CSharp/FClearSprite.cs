using System;
using UnityEngine;

// Token: 0x02000188 RID: 392
public class FClearSprite
{
	// Token: 0x0600117C RID: 4476 RVA: 0x00064058 File Offset: 0x00062258
	public FClearSprite()
	{
		this.stage = Main.Instance.Scene.CityStage;
		this.clearSprite = new FGeoSprite(GeoFactory.Instance.UnitSquare, Main.Instance.Scene.BackgroundPartitionId, 0, null, -1, null);
		this.clearSprite.scaleX = (float)Screen.width;
		this.clearSprite.scaleY = (float)Screen.height;
		this.HandleResolutionChanged();
	}

	// Token: 0x0600117D RID: 4477 RVA: 0x00004B87 File Offset: 0x00002D87
	public void HandleResolutionChanged()
	{
	}

	// Token: 0x0600117E RID: 4478 RVA: 0x000640D0 File Offset: 0x000622D0
	public void HandleThemeChanged(Theme theme, bool instant = false)
	{
		if (this.clearSprite != null)
		{
			Color32 color = theme.BackgroundColor;
			if (instant)
			{
				this.clearSprite.color = color;
				return;
			}
			Go.to(this.clearSprite, Constants.THEME_TWEEN_DURATION, new GoTweenConfig().color32Prop("color", color, false).setEaseType(Constants.THEME_TWEEN_EASE_TYPE));
		}
	}

	// Token: 0x0600117F RID: 4479 RVA: 0x00064130 File Offset: 0x00062330
	public void Update()
	{
		if (this.clearSprite != null && this.enabled)
		{
			Vector2 vector = this.stage.GlobalToLocal(Vector2.zero);
			this.clearSprite.x = vector.x;
			this.clearSprite.y = vector.y;
			this.clearSprite.rotation = -this.stage.rotation;
			this.clearSprite.scale = this.NativeWidth / this.stage.scale;
		}
	}

	// Token: 0x170004FA RID: 1274
	// (get) Token: 0x06001180 RID: 4480 RVA: 0x000641B4 File Offset: 0x000623B4
	private float NativeWidth
	{
		get
		{
			float num = Futile.screen.width;
			if (Main.Instance.AspectRatio > Main.DefaultAspectRatio)
			{
				num = Futile.screen.height * Main.DefaultAspectRatio;
			}
			return num;
		}
	}

	// Token: 0x04000A18 RID: 2584
	private FStage stage;

	// Token: 0x04000A19 RID: 2585
	private FGeoSprite clearSprite;

	// Token: 0x04000A1A RID: 2586
	private bool enabled;
}
