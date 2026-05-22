using System;

// Token: 0x02000150 RID: 336
public class StationHighlight : FContainer
{
	// Token: 0x06000F29 RID: 3881 RVA: 0x000578EC File Offset: 0x00055AEC
	public StationHighlight(Station station, int lineIndex)
	{
		this.lineIndex = lineIndex;
		this.geo = GeoFactory.Instance.GetStationHighlightSprite(station.Type, station.Theme.GetLineColor(lineIndex, false));
		this.AddChild(this.geo);
		base.SetPosition(station.Position);
		this.ScaleIn(0.65f, 0f);
		station.City.CityLayer.StationHighlightLayer.AddChild(this);
	}

	// Token: 0x06000F2A RID: 3882 RVA: 0x00057967 File Offset: 0x00055B67
	public void Release(bool tween = true)
	{
		if (tween)
		{
			Go.killAllTweensWithTarget(this);
			this.ScaleOut(0.45f, 0f);
			return;
		}
		base.RemoveFromContainer();
	}

	// Token: 0x17000442 RID: 1090
	// (get) Token: 0x06000F2B RID: 3883 RVA: 0x00057989 File Offset: 0x00055B89
	public int LineIndex
	{
		get
		{
			return this.lineIndex;
		}
	}

	// Token: 0x06000F2C RID: 3884 RVA: 0x00057991 File Offset: 0x00055B91
	public void UpdateScale(float stationScale)
	{
		this.geo.scale = stationScale;
	}

	// Token: 0x04000811 RID: 2065
	private FInstancedGeoSprite geo;

	// Token: 0x04000812 RID: 2066
	private int lineIndex;
}
