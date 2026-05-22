using System;

// Token: 0x02000151 RID: 337
public class StationPulse
{
	// Token: 0x06000F2E RID: 3886 RVA: 0x0005799F File Offset: 0x00055B9F
	public void Release()
	{
		if (this.sprite != null)
		{
			this.sprite.RemoveFromContainer();
		}
	}

	// Token: 0x06000F2F RID: 3887 RVA: 0x000579B4 File Offset: 0x00055BB4
	public void Update()
	{
		if (this.tween == null)
		{
			return;
		}
		if (this.tween.state == GoTweenState.Complete)
		{
			this.tween.destroy();
			this.tween = null;
			this.sprite.RemoveFromContainer();
		}
	}

	// Token: 0x06000F30 RID: 3888 RVA: 0x000579EC File Offset: 0x00055BEC
	public void PulseIn(Station station, Line line)
	{
		this.Configure(station, line);
		this.sprite.scale = 1f;
		this.sprite.alpha = 155;
		GoTweenFlow goTweenFlow = new GoTweenFlow();
		goTweenFlow.insert(0f, new GoTween(this.sprite, 0.8f, new GoTweenConfig().floatProp("scale", 8f * this.GetDefaultScale(station), false).setEaseType(GoEaseType.ExpoOut), null));
		goTweenFlow.insert(0f, new GoTween(this.sprite, 0.8f, new GoTweenConfig().intProp("alpha", 0, false).setEaseType(GoEaseType.CubicOut), null));
		goTweenFlow.play();
		this.tween = goTweenFlow;
	}

	// Token: 0x06000F31 RID: 3889 RVA: 0x00057AAC File Offset: 0x00055CAC
	public void PulseOut(Station station, Line line)
	{
		this.Configure(station, line);
		this.sprite.scale = 10f * this.GetDefaultScale(station);
		this.sprite.alpha = 1;
		GoTweenFlow goTweenFlow = new GoTweenFlow();
		goTweenFlow.insert(0f, new GoTween(this.sprite, 0.8f, new GoTweenConfig().floatProp("scale", 1f, false).setEaseType(GoEaseType.CubicIn), null));
		goTweenFlow.insert(0f, new GoTween(this.sprite, 0.8f, new GoTweenConfig().intProp("alpha", 155, false).setEaseType(GoEaseType.CircIn), null));
		goTweenFlow.play();
		this.tween = goTweenFlow;
	}

	// Token: 0x06000F32 RID: 3890 RVA: 0x00057B6C File Offset: 0x00055D6C
	private void Configure(Station station, Line line)
	{
		if (this.tween != null)
		{
			this.tween.destroy();
			this.tween = null;
		}
		if (this.sprite == null)
		{
			this.sprite = new FInstancedGeoSprite(GeoFactory.Instance.UnitCircle, Main.Instance.Scene.StationHighlightPartitionId, 0, FInstancedGeoShader.Standard);
		}
		this.sprite.SetPosition(station.Position);
		this.sprite.color = line.Color;
		station.City.CityLayer.StationWarningLayer.AddChild(this.sprite);
	}

	// Token: 0x06000F33 RID: 3891 RVA: 0x00057BFE File Offset: 0x00055DFE
	public float GetDefaultScale(Station station)
	{
		return 1f / station.City.CityLayer.scale * 36f * 0.5f;
	}

	// Token: 0x04000813 RID: 2067
	private StationType type;

	// Token: 0x04000814 RID: 2068
	private FInstancedGeoSprite sprite;

	// Token: 0x04000815 RID: 2069
	private AbstractGoTween tween;
}
