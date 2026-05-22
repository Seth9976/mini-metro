using System;
using UI;
using UnityEngine;

// Token: 0x020000F2 RID: 242
public class BusterSprite
{
	// Token: 0x06000879 RID: 2169 RVA: 0x00032F54 File Offset: 0x00031154
	public BusterSprite(City city)
	{
		this.circleSprite = GeoFactory.Instance.GetErrorCircle(city.Theme);
		this.barSprite = GeoFactory.Instance.GetErrorBar(city.Theme);
		city.CityLayer.SuperLineLayer.AddChild(this.circleSprite);
		city.CityLayer.LineErrorLayer.AddChild(this.barSprite);
	}

	// Token: 0x0600087A RID: 2170 RVA: 0x00032FD5 File Offset: 0x000311D5
	public void Release()
	{
		this.circleSprite.RemoveFromContainer();
		this.barSprite.RemoveFromContainer();
	}

	// Token: 0x0600087B RID: 2171 RVA: 0x00032FED File Offset: 0x000311ED
	public void SetPosition(Vector2 position)
	{
		this.circleSprite.SetPosition(position);
		this.barSprite.SetPosition(position);
	}

	// Token: 0x170001D9 RID: 473
	// (get) Token: 0x0600087C RID: 2172 RVA: 0x00033007 File Offset: 0x00031207
	// (set) Token: 0x0600087D RID: 2173 RVA: 0x0003300F File Offset: 0x0003120F
	public int Alpha
	{
		get
		{
			return this.alpha;
		}
		set
		{
			this.alpha = value;
			this.circleSprite.alpha = value;
			this.barSprite.alpha = value;
		}
	}

	// Token: 0x170001DA RID: 474
	// (get) Token: 0x0600087E RID: 2174 RVA: 0x00033030 File Offset: 0x00031230
	// (set) Token: 0x0600087F RID: 2175 RVA: 0x00033038 File Offset: 0x00031238
	public float Scale
	{
		get
		{
			return this.scale;
		}
		set
		{
			this.scale = value;
			this.circleSprite.scale = value;
			this.barSprite.scale = value;
		}
	}

	// Token: 0x06000880 RID: 2176 RVA: 0x00033059 File Offset: 0x00031259
	public void HandleThemeChanged(Theme theme)
	{
		this.circleSprite.color = global::UI.Constants.ERROR_RED.GetColor(theme);
		this.barSprite.color = global::UI.Constants.ERROR_RED.GetColor(theme);
	}

	// Token: 0x06000881 RID: 2177 RVA: 0x00033087 File Offset: 0x00031287
	public override string ToString()
	{
		return "[BusterSprite]";
	}

	// Token: 0x04000509 RID: 1289
	private FGeoSprite circleSprite;

	// Token: 0x0400050A RID: 1290
	private FGeoSprite barSprite;

	// Token: 0x0400050B RID: 1291
	private int alpha = 255;

	// Token: 0x0400050C RID: 1292
	private float scale = 1f;
}
