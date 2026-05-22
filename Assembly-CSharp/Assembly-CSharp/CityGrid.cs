using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000FF RID: 255
public class CityGrid : FContainer
{
	// Token: 0x06000A23 RID: 2595 RVA: 0x0003CA7C File Offset: 0x0003AC7C
	public CityGrid(City city)
	{
		Rect safeVisibleArea = city.GetSafeVisibleArea(0.5f);
		this.showAlpha = city.Theme.Grid.Alpha;
		this.GenerateGridGeo(this.gridSize, city.Theme.Grid.Thickness, city.Theme.Grid.Color, this.showAlpha, safeVisibleArea, city.Layer, false, city.Layer == 1);
	}

	// Token: 0x06000A24 RID: 2596 RVA: 0x0003CB0C File Offset: 0x0003AD0C
	public CityGrid(float gridSize, float gridThickness, CircadianColor color, int alpha, Rect gridArea, int layer, bool shrinkToFit, City city = null)
	{
		bool flag = city != null;
		this.layer = layer;
		this.showAlpha = alpha;
		this.GenerateGridGeo(gridSize, gridThickness * 10f, color, this.showAlpha, gridArea, layer, shrinkToFit, flag);
		if (flag)
		{
			this.GenerateStationCircles(city, false);
		}
	}

	// Token: 0x06000A25 RID: 2597 RVA: 0x0003CB74 File Offset: 0x0003AD74
	public void GenerateStationCircles(City city, bool displayImmediately = false)
	{
		if (this.circleSprites != null && this.circleSprites.Count > 0)
		{
			foreach (FGeoSprite fgeoSprite in this.circleSprites)
			{
				fgeoSprite.RemoveFromContainer();
			}
			this.circleSprites.Clear();
		}
		this.circleSprites = this.circleSprites ?? new List<FGeoSprite>();
		if (city.StationCount == 0)
		{
			return;
		}
		FGeo fgeo = null;
		FShader mask = FShader.Mask;
		for (int i = 0; i < city.StationCount; i++)
		{
			Vector2 position = city.GetStation(i).Position;
			FPath fpath = new FPath(false);
			fpath.AddCircle(position, Constants.SANDBOX_STATION_PROXIMITY_DISTANCE, 1f);
			FGeo fgeo2 = fpath.Fill(FFillType.TriangleFanMidpoint, null, true);
			if (fgeo != null && !fgeo.CanAddGeo(fgeo2))
			{
				this.circleSprites.Add(new FGeoSprite(fgeo, Main.Instance.Scene.GridMaskPartitionId, this.layer, mask, -1, null));
				fgeo = null;
			}
			if (fgeo == null)
			{
				fgeo = fgeo2;
			}
			else
			{
				fgeo.AddGeo(fgeo2);
			}
		}
		this.circleSprites.Add(new FGeoSprite(fgeo, Main.Instance.Scene.GridMaskPartitionId, this.layer, mask, -1, null));
		if (displayImmediately)
		{
			foreach (FGeoSprite fgeoSprite2 in this.circleSprites)
			{
				this.AddChild(fgeoSprite2);
			}
		}
	}

	// Token: 0x06000A26 RID: 2598 RVA: 0x0003CD14 File Offset: 0x0003AF14
	private static int LowestFactorGreaterThan(float multiple, float minValue)
	{
		float num = minValue / multiple;
		if (num <= 0f)
		{
			return Mathf.CeilToInt(num);
		}
		return Mathf.FloorToInt(num);
	}

	// Token: 0x06000A27 RID: 2599 RVA: 0x0003CD3C File Offset: 0x0003AF3C
	private void GenerateGridGeo(float gridSize, float gridThickness, CircadianColor color, int alpha, Rect gridArea, int layer, bool shrinkToFit = false, bool isMasked = false)
	{
		int num = (shrinkToFit ? 0 : 1);
		int num2 = CityGrid.LowestFactorGreaterThan(gridSize, gridArea.min.x) - num;
		float num3 = (float)num2 * gridSize;
		int num4 = Mathf.FloorToInt((gridArea.max.x - num3) / gridSize) + num;
		float num5 = (float)(num2 + num4) * gridSize;
		int num6 = CityGrid.LowestFactorGreaterThan(gridSize, gridArea.min.y) - num;
		float num7 = (float)num6 * gridSize;
		int num8 = Mathf.FloorToInt((gridArea.max.y - num7) / gridSize) + num;
		float num9 = (float)(num6 + num8) * gridSize;
		FPath fpath = new FPath(2, false);
		FSolidBrush fsolidBrush = new FSolidBrush(gridThickness, -1f, -1f);
		for (int i = 0; i <= num4; i++)
		{
			float num10 = (float)(num2 + i) * gridSize;
			fpath.SetPoint(0, new Vector2(num10, num7));
			fpath.SetPoint(1, new Vector2(num10, num9));
			if (this.gridGeo == null)
			{
				this.gridGeo = fpath.Stroke(fsolidBrush, FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All);
			}
			else
			{
				this.gridGeo.AddGeo(fpath.Stroke(fsolidBrush, FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All));
			}
		}
		for (int j = 0; j <= num8; j++)
		{
			float num11 = (float)(num6 + j) * gridSize;
			fpath.SetPoint(0, new Vector2(num3, num11));
			fpath.SetPoint(1, new Vector2(num5, num11));
			if (this.gridGeo == null)
			{
				this.gridGeo = fpath.Stroke(fsolidBrush, FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All);
			}
			else
			{
				this.gridGeo.AddGeo(fpath.Stroke(fsolidBrush, FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All));
			}
		}
		FShader fshader = (isMasked ? FShader.AlphaFringeMasked : FShader.AlphaFringe);
		this.sprite = new FGeoSprite(this.gridGeo, Main.Instance.Scene.GridPartitionId, layer, fshader, -1, null);
		this.sprite.color = color;
		this.sprite.alpha = alpha;
		this.AddChild(this.sprite);
	}

	// Token: 0x06000A28 RID: 2600 RVA: 0x0003CF70 File Offset: 0x0003B170
	public void Show(bool tween = false)
	{
		Go.killAllTweensWithTarget(this.sprite);
		if (tween)
		{
			Go.to(this.sprite, Constants.THEME_TWEEN_DURATION, new GoTweenConfig().intProp("alpha", this.showAlpha, false).setEaseType(Constants.THEME_TWEEN_EASE_TYPE));
		}
		else
		{
			this.sprite.alpha = this.showAlpha;
		}
		this.SetMaskEnabled(true);
	}

	// Token: 0x06000A29 RID: 2601 RVA: 0x0003CFD8 File Offset: 0x0003B1D8
	public void Hide(bool tween = false)
	{
		Go.killAllTweensWithTarget(this.sprite);
		if (tween)
		{
			Go.to(this.sprite, Constants.THEME_TWEEN_DURATION, new GoTweenConfig().intProp("alpha", 0, false).setEaseType(Constants.THEME_TWEEN_EASE_TYPE)).setOnCompleteHandler(delegate(AbstractGoTween c)
			{
				this.SetMaskEnabled(false);
			});
			return;
		}
		this.sprite.alpha = 0;
		this.SetMaskEnabled(false);
	}

	// Token: 0x06000A2A RID: 2602 RVA: 0x0003D044 File Offset: 0x0003B244
	public void Release()
	{
		if (this.obstacleMaskSprite != null)
		{
			this.obstacleMaskSprite.Destroy();
			this.obstacleMaskSprite = null;
		}
		if (this.obstacleMaskTexture != null)
		{
			this.obstacleMaskTexture.Release();
			this.obstacleMaskTexture = null;
		}
		base.RemoveFromContainer();
	}

	// Token: 0x06000A2B RID: 2603 RVA: 0x0003D094 File Offset: 0x0003B294
	public void HandleThemeChanged(Theme theme, bool sandboxGrid = false)
	{
		Go.killAllTweensWithTarget(this.sprite);
		if (!sandboxGrid)
		{
			Go.to(this.sprite, Constants.THEME_TWEEN_DURATION, new GoTweenConfig().color32Prop("color", theme.Grid.Color, false).setEaseType(Constants.THEME_TWEEN_EASE_TYPE));
			return;
		}
		Go.to(this.sprite, Constants.THEME_TWEEN_DURATION, new GoTweenConfig().color32Prop("color", theme.SandboxGridColor, false).setEaseType(Constants.THEME_TWEEN_EASE_TYPE));
	}

	// Token: 0x06000A2C RID: 2604 RVA: 0x0003D124 File Offset: 0x0003B324
	public void GenerateObstacleMask(Game game)
	{
		if (this.obstacleMaskSprite != null || (Main.Instance.DeviceGraphicsProperties & DeviceGraphicsProperties.FastMemoryAccess) != DeviceGraphicsProperties.FastMemoryAccess)
		{
			return;
		}
		Camera camera = Futile.instance.camera;
		RenderTexture active = RenderTexture.active;
		Texture obstacleImage = CityGrid.GetObstacleImage(game, true);
		obstacleImage.name = "Obstacle Islands Image";
		Texture obstacleImage2 = CityGrid.GetObstacleImage(game, false);
		obstacleImage2.name = "Obstacle Image";
		Material material = new Material(Shader.Find("AlphaBlur"));
		material.SetFloat("_Strength", 1f);
		int num = 512;
		float[] array = new float[] { 1f, 2f };
		for (int i = 0; i < 2; i++)
		{
			material.SetFloat(string.Format("_OffsetX{0}", i + 1), array[i] / (float)num);
			material.SetFloat(string.Format("_OffsetY{0}", i + 1), array[i] / (float)num);
		}
		this.obstacleMaskTexture = new RenderTexture(num, num, 0);
		RenderTexture renderTexture = this.obstacleMaskTexture;
		RenderTexture temporary = RenderTexture.GetTemporary(num, num);
		Material material2 = new Material(Shader.Find("SubtractShader"));
		material2.SetTexture("_ObstacleTex", obstacleImage2);
		Graphics.Blit(obstacleImage, renderTexture, material2);
		Graphics.Blit(renderTexture, temporary, material, 0);
		Graphics.Blit(temporary, renderTexture, material, 1);
		Graphics.Blit(renderTexture, temporary, material, 0);
		Graphics.Blit(temporary, renderTexture, material, 1);
		Futile.instance.camera.targetTexture = active;
		Futile.atlasManager.LoadAtlasFromTexture("ObstacleMask", renderTexture);
		this.obstacleMaskSprite = new FSprite("ObstacleMask", FShader.AlphaMask, Main.Instance.Scene.GridMaskPartitionId, this.layer);
		Rect safeVisibleArea = game.City.GetSafeVisibleArea(game.City.Definition.EndZoom - 0.05f);
		this.obstacleMaskSprite.width = safeVisibleArea.width;
		this.obstacleMaskSprite.height = safeVisibleArea.height;
		this.obstacleMaskSprite.x = safeVisibleArea.center.x;
		this.obstacleMaskSprite.y = safeVisibleArea.center.y;
		Futile.atlasManager.UnloadAtlas("ObstacleMask");
		global::UnityEngine.Object.Destroy(material2);
		global::UnityEngine.Object.Destroy(material);
		Resources.UnloadUnusedAssets();
	}

	// Token: 0x06000A2D RID: 2605 RVA: 0x0003D36C File Offset: 0x0003B56C
	private void SetMaskEnabled(bool enabled)
	{
		if (enabled)
		{
			if (this.circleSprites != null)
			{
				foreach (FGeoSprite fgeoSprite in this.circleSprites)
				{
					this.AddChild(fgeoSprite);
				}
			}
			if (this.obstacleMaskSprite != null)
			{
				this.AddChild(this.obstacleMaskSprite);
				return;
			}
		}
		else
		{
			if (this.circleSprites != null)
			{
				foreach (FGeoSprite fgeoSprite2 in this.circleSprites)
				{
					fgeoSprite2.RemoveFromContainer();
				}
			}
			if (this.obstacleMaskSprite != null)
			{
				this.obstacleMaskSprite.RemoveFromContainer();
			}
		}
	}

	// Token: 0x06000A2E RID: 2606 RVA: 0x0003D43C File Offset: 0x0003B63C
	private static Texture GetObstacleImage(Game game, bool exlusivelyInvertedObstacles = false)
	{
		Color backgroundColor = Futile.instance.camera.backgroundColor;
		Futile.instance.camera.backgroundColor = new Color(1f, 1f, 1f, 0f);
		game.City.CityLayer.BackgroundLayer.isVisible = false;
		game.City.CityLayer.TerminatorLayer.isVisible = false;
		game.City.CityLayer.TrainLayer.isVisible = false;
		game.City.CityLayer.StationWarningLayer.isVisible = false;
		game.City.CityLayer.StationHighlightLayer.isVisible = false;
		game.City.CityLayer.TimerLayer.isVisible = false;
		game.City.CityLayer.StationLayer.isVisible = false;
		game.City.CityLayer.MessageLayer.isVisible = false;
		game.City.CityLayer.LineLayer.isVisible = false;
		game.City.CityLayer.TrainLayer.isVisible = false;
		game.City.CityLayer.MenuLayer.isVisible = false;
		game.HudScreen.Frame.isVisible = false;
		if (game.City.CityGrid != null)
		{
			game.City.CityGrid.Hide(false);
		}
		foreach (Obstacle obstacle in game.City.obstacles)
		{
			if ((exlusivelyInvertedObstacles && !obstacle.IsInverted && !obstacle.IsTransitional) || (obstacle.IsDecoration && !obstacle.IsTransitional))
			{
				obstacle.IsVisible = false;
			}
		}
		float zoom = game.City.Zoom;
		game.City.Zoom = game.City.Definition.EndZoom - 0.05f;
		Vector2 offset = game.City.Offset;
		game.City.Offset = Vector2.zero;
		Camera camera = Futile.instance.camera;
		RenderTexture temporary = RenderTexture.GetTemporary(Screen.width, Screen.height);
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = temporary;
		camera.targetTexture = temporary;
		Futile.instance.Redraw();
		camera.Render();
		foreach (Obstacle obstacle2 in game.City.obstacles)
		{
			if (!obstacle2.IsTransitional)
			{
				obstacle2.IsVisible = false;
				obstacle2.IsVisible = true;
			}
		}
		if (game.City.CityGrid != null)
		{
			game.City.CityGrid.Show(false);
		}
		game.City.Zoom = zoom;
		game.City.Offset = offset;
		game.City.CityLayer.BackgroundLayer.isVisible = true;
		game.City.CityLayer.TerminatorLayer.isVisible = true;
		game.City.CityLayer.TrainLayer.isVisible = true;
		game.City.CityLayer.StationWarningLayer.isVisible = true;
		game.City.CityLayer.StationHighlightLayer.isVisible = true;
		game.City.CityLayer.TimerLayer.isVisible = true;
		game.City.CityLayer.StationLayer.isVisible = true;
		game.City.CityLayer.MessageLayer.isVisible = true;
		game.City.CityLayer.LineLayer.isVisible = true;
		game.City.CityLayer.TrainLayer.isVisible = true;
		game.City.CityLayer.MenuLayer.isVisible = true;
		game.HudScreen.Frame.isVisible = true;
		camera.backgroundColor = backgroundColor;
		return temporary;
	}

	// Token: 0x040005C5 RID: 1477
	private FGeoSprite sprite;

	// Token: 0x040005C6 RID: 1478
	private List<FGeoSprite> circleSprites;

	// Token: 0x040005C7 RID: 1479
	private FSprite obstacleMaskSprite;

	// Token: 0x040005C8 RID: 1480
	private RenderTexture obstacleMaskTexture;

	// Token: 0x040005C9 RID: 1481
	private FGeo gridGeo;

	// Token: 0x040005CA RID: 1482
	private int gridCountX;

	// Token: 0x040005CB RID: 1483
	private int gridCountY;

	// Token: 0x040005CC RID: 1484
	private float gridSize = 180f;

	// Token: 0x040005CD RID: 1485
	private int showAlpha = 255;

	// Token: 0x040005CE RID: 1486
	private int layer;
}
