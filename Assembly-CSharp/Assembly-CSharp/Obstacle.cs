using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200012E RID: 302
public class Obstacle
{
	// Token: 0x17000376 RID: 886
	// (get) Token: 0x06000CDA RID: 3290 RVA: 0x0004C098 File Offset: 0x0004A298
	// (set) Token: 0x06000CDB RID: 3291 RVA: 0x0004C0A0 File Offset: 0x0004A2A0
	public bool IsInverted { get; private set; }

	// Token: 0x17000377 RID: 887
	// (get) Token: 0x06000CDC RID: 3292 RVA: 0x0004C0A9 File Offset: 0x0004A2A9
	// (set) Token: 0x06000CDD RID: 3293 RVA: 0x0004C0B1 File Offset: 0x0004A2B1
	public bool IsDecoration { get; private set; }

	// Token: 0x06000CDE RID: 3294 RVA: 0x0004C0BC File Offset: 0x0004A2BC
	public Obstacle(City city, ObstacleDefinition definition)
	{
		this.city = city;
		this.footprint = new ObstacleFootprint(definition.Path);
		this.IsInverted = definition.IsInverted;
		this.IsDecoration = definition.IsDecoration;
		this.isTransitional = definition.IsTransitional;
		if (!city.IsPreview && definition.IsVisual)
		{
			this.bodySprite = new ObstacleBodySprite(city, definition.BodyGeo, this.IsInverted, definition.HasOverrideColor ? definition.OverrideColor : null, definition.EdgeGeo != null && definition.HasOverrideOutline);
			this.edgeSprite = ((definition.EdgeGeo != null) ? new ObstacleEdgeSprite(city, definition.EdgeGeo, definition.HasOverrideOutline ? definition.OverrideOutlineColor : null) : null);
			this.Alpha = definition.Alpha;
		}
	}

	// Token: 0x06000CDF RID: 3295 RVA: 0x0004C18F File Offset: 0x0004A38F
	public void Release()
	{
		if (this.bodySprite != null)
		{
			this.bodySprite.Release();
		}
		if (this.edgeSprite != null)
		{
			this.edgeSprite.Release();
		}
	}

	// Token: 0x17000378 RID: 888
	// (set) Token: 0x06000CE0 RID: 3296 RVA: 0x0004C1B7 File Offset: 0x0004A3B7
	public int Alpha
	{
		set
		{
			if (this.bodySprite != null)
			{
				this.bodySprite.alpha = value;
			}
			if (this.edgeSprite != null)
			{
				this.edgeSprite.alpha = value;
			}
		}
	}

	// Token: 0x06000CE1 RID: 3297 RVA: 0x0004C1E1 File Offset: 0x0004A3E1
	public bool Contains(Vector2 point)
	{
		return this.footprint.Contains(point);
	}

	// Token: 0x06000CE2 RID: 3298 RVA: 0x0004C1EF File Offset: 0x0004A3EF
	public List<TrackSection> GetCrossings(LinkFootprint linkFootprint, bool reverse)
	{
		if (this.IsTransitional)
		{
			return null;
		}
		return this.footprint.GetCrossings(linkFootprint, reverse);
	}

	// Token: 0x06000CE3 RID: 3299 RVA: 0x0004C208 File Offset: 0x0004A408
	public List<TrackPosition> GetCrossings(Track firstTrack, Track lastTrack, bool reverse)
	{
		if (this.IsTransitional)
		{
			return null;
		}
		return this.footprint.GetCrossings(firstTrack, lastTrack, reverse);
	}

	// Token: 0x06000CE4 RID: 3300 RVA: 0x0004C222 File Offset: 0x0004A422
	public void HandleThemeChanged(City city)
	{
		if (this.bodySprite != null)
		{
			this.bodySprite.HandleThemeChanged(city, this.IsInverted);
		}
		if (this.edgeSprite != null)
		{
			this.edgeSprite.HandleThemeChanged(city, this.IsInverted);
		}
	}

	// Token: 0x17000379 RID: 889
	// (get) Token: 0x06000CE5 RID: 3301 RVA: 0x0004C258 File Offset: 0x0004A458
	public bool IsTransitional
	{
		get
		{
			return this.isTransitional;
		}
	}

	// Token: 0x1700037A RID: 890
	// (get) Token: 0x06000CE6 RID: 3302 RVA: 0x0004C260 File Offset: 0x0004A460
	// (set) Token: 0x06000CE7 RID: 3303 RVA: 0x0004C27C File Offset: 0x0004A47C
	public bool IsVisible
	{
		get
		{
			return this.bodySprite != null && this.bodySprite.container != null;
		}
		set
		{
			if (this.IsVisible == value)
			{
				return;
			}
			if (this.bodySprite == null)
			{
				return;
			}
			if (value)
			{
				FContainer obstacleLayer = this.city.CityLayer.ObstacleLayer;
				if (this.bodySprite != null)
				{
					obstacleLayer.AddChild(this.bodySprite);
				}
				if (this.edgeSprite != null)
				{
					obstacleLayer.AddChild(this.edgeSprite);
					return;
				}
			}
			else
			{
				if (this.bodySprite != null)
				{
					this.bodySprite.RemoveFromContainer();
				}
				if (this.edgeSprite != null)
				{
					this.edgeSprite.RemoveFromContainer();
				}
			}
		}
	}

	// Token: 0x040006CF RID: 1743
	private City city;

	// Token: 0x040006D0 RID: 1744
	private ObstacleFootprint footprint;

	// Token: 0x040006D3 RID: 1747
	private bool isTransitional;

	// Token: 0x040006D4 RID: 1748
	private ObstacleBodySprite bodySprite;

	// Token: 0x040006D5 RID: 1749
	private ObstacleEdgeSprite edgeSprite;
}
