using System;
using UI;
using UnityEngine;

// Token: 0x02000327 RID: 807
public class TimerSprite : FContainer
{
	// Token: 0x06002207 RID: 8711 RVA: 0x000D989C File Offset: 0x000D7A9C
	public TimerSprite(Station station)
	{
		this.partitionId = Main.Instance.Scene.TimerPartitionId;
		this.layer = 0;
		base.SetPosition(station.Position);
		this.radius = 45f;
		station.City.CityLayer.TimerLayer.AddChild(this);
	}

	// Token: 0x06002208 RID: 8712 RVA: 0x000D9910 File Offset: 0x000D7B10
	public TimerSprite(Vector2 position, float radius)
	{
		this.partitionId = Main.Instance.Scene.MenuGeoPartitionId;
		this.layer = 1;
		base.SetPosition(position);
		this.radius = radius;
	}

	// Token: 0x06002209 RID: 8713 RVA: 0x0004C405 File Offset: 0x0004A605
	public void Release()
	{
		base.RemoveFromContainer();
	}

	// Token: 0x0600220A RID: 8714 RVA: 0x000D9963 File Offset: 0x000D7B63
	public void ForceCompletion(float completion)
	{
		this.completion = completion;
		this.centreSpriteAlpha = 1f;
		this.timerDirection = TimerSprite.Direction.INCREASING;
		if (this.centreSpriteTween != null)
		{
			this.centreSpriteTween.destroy();
			this.centreSpriteTween = null;
		}
		this.UpdateGeo();
	}

	// Token: 0x1700088F RID: 2191
	// (get) Token: 0x0600220B RID: 8715 RVA: 0x000D999E File Offset: 0x000D7B9E
	// (set) Token: 0x0600220C RID: 8716 RVA: 0x000D99A8 File Offset: 0x000D7BA8
	public float Completion
	{
		get
		{
			return this.completion;
		}
		set
		{
			if (this.completion == value)
			{
				return;
			}
			if (this.completion == 0f)
			{
				this.centreSpriteAlpha = 1f;
				this.timerDirection = TimerSprite.Direction.INCREASING;
				if (this.centreSpriteTween != null)
				{
					this.centreSpriteTween.destroy();
					this.centreSpriteTween = null;
				}
			}
			else if (value < this.completion && this.timerDirection == TimerSprite.Direction.INCREASING)
			{
				this.timerDirection = TimerSprite.Direction.DECREASING;
				this.FadeCentreSprite(0f);
			}
			else if (value > this.completion && this.timerDirection == TimerSprite.Direction.DECREASING)
			{
				this.timerDirection = TimerSprite.Direction.INCREASING;
				this.FadeCentreSprite(1f);
			}
			this.completion = value;
			this.UpdateGeo();
		}
	}

	// Token: 0x0600220D RID: 8717 RVA: 0x000D9A50 File Offset: 0x000D7C50
	private void UpdateGeo()
	{
		if (this.centreSprite != null)
		{
			this.centreSprite.RemoveFromContainer();
			this.centreSprite = null;
		}
		if (this.fringeSprite != null)
		{
			this.fringeSprite.RemoveFromContainer();
			this.fringeSprite = null;
		}
		if (this.ringSprite != null)
		{
			this.ringSprite.RemoveFromContainer();
			this.ringSprite = null;
		}
		if (this.completion >= 1f)
		{
			this.centreSprite = new FGeoSprite(GeoFactory.Instance.UnitCircle, this.partitionId, this.layer, null, -1, null);
			this.centreSprite.color = global::UI.Constants.BLACK;
			this.centreSprite.alpha = (int)((float)this.GetAlpha() * this.centreSpriteAlpha);
			this.centreSprite.scale = this.radius;
			this.AddChild(this.centreSprite);
			return;
		}
		if (this.completion > 0f)
		{
			this.centreSprite = this.CreateCentreGeometry();
			this.fringeSprite = this.CreateFringeGeometry();
			this.ringSprite = this.CreateRingGeometry();
		}
	}

	// Token: 0x0600220E RID: 8718 RVA: 0x000D9B5C File Offset: 0x000D7D5C
	private FGeoSprite CreateCentreGeometry()
	{
		if (this.centreSpriteAlpha <= 0f)
		{
			return null;
		}
		bool flag = this.centreSpriteAlpha < 1f;
		FGeoSprite timerCentre = GeoFactory.Instance.GetTimerCentre(flag ? (this.radius * 0.8f) : this.radius, !flag, this.completion, this.partitionId, this.layer);
		timerCentre.color = global::UI.Constants.BLACK;
		timerCentre.alpha = (int)((float)this.GetAlpha() * this.centreSpriteAlpha);
		this.AddChild(timerCentre);
		return timerCentre;
	}

	// Token: 0x0600220F RID: 8719 RVA: 0x000D9BEC File Offset: 0x000D7DEC
	private FGeoSprite CreateFringeGeometry()
	{
		if (this.centreSpriteAlpha >= 1f)
		{
			return null;
		}
		FGeoSprite timerFringe = GeoFactory.Instance.GetTimerFringe(this.radius * 0.82f, this.radius * 0.02f, this.GetAlpha(), (int)((float)this.GetAlpha() * this.centreSpriteAlpha), this.completion, this.partitionId, this.layer);
		timerFringe.color = global::UI.Constants.BLACK;
		this.AddChild(timerFringe);
		return timerFringe;
	}

	// Token: 0x06002210 RID: 8720 RVA: 0x000D9C6C File Offset: 0x000D7E6C
	private FGeoSprite CreateRingGeometry()
	{
		if (this.centreSpriteAlpha >= 1f)
		{
			return null;
		}
		FGeoSprite timerRing = GeoFactory.Instance.GetTimerRing(this.radius, this.radius * 0.18f, this.completion, this.partitionId, this.layer, null);
		timerRing.color = global::UI.Constants.BLACK;
		timerRing.alpha = this.GetAlpha();
		this.AddChild(timerRing);
		return timerRing;
	}

	// Token: 0x06002211 RID: 8721 RVA: 0x000D9CDC File Offset: 0x000D7EDC
	private int GetAlpha()
	{
		if (this.completion < 0.5f)
		{
			return (int)(255f * (0.3f + 0.2f * (this.completion * 2f)));
		}
		if (this.completion < 0.75f)
		{
			return (int)(255f * (0.5f + 0.2f * ((this.completion - 0.5f) * 4f)));
		}
		return (int)(255f * (0.7f + 0.2f * ((this.completion - 0.75f) * 4f)));
	}

	// Token: 0x06002212 RID: 8722 RVA: 0x000D9D70 File Offset: 0x000D7F70
	private void FadeCentreSprite(float targetAlpha)
	{
		if (this.centreSpriteTween != null)
		{
			this.centreSpriteTween.destroy();
		}
		float num = 1.33f * Mathf.Abs(targetAlpha - this.CentreSpriteAlpha);
		if (num > 0f)
		{
			this.centreSpriteTween = Go.to(this, num, new GoTweenConfig().floatProp("CentreSpriteAlpha", targetAlpha, false).setEaseType(GoEaseType.Linear));
		}
	}

	// Token: 0x17000890 RID: 2192
	// (get) Token: 0x06002213 RID: 8723 RVA: 0x000D9DD0 File Offset: 0x000D7FD0
	// (set) Token: 0x06002214 RID: 8724 RVA: 0x000D9DD8 File Offset: 0x000D7FD8
	public float CentreSpriteAlpha
	{
		get
		{
			return this.centreSpriteAlpha;
		}
		set
		{
			this.centreSpriteAlpha = value;
			if (this.centreSprite != null)
			{
				this.centreSprite.alpha = (int)((float)this.GetAlpha() * this.centreSpriteAlpha);
			}
			if (this.fringeSprite != null)
			{
				this.fringeSprite.RemoveFromContainer();
			}
			if (this.completion > 0f)
			{
				this.fringeSprite = this.CreateFringeGeometry();
			}
		}
	}

	// Token: 0x06002215 RID: 8725 RVA: 0x000D9E3C File Offset: 0x000D803C
	public void HandleThemeChanged()
	{
		if (this.ringSprite != null)
		{
			this.ringSprite.color = global::UI.Constants.BLACK;
		}
		if (this.fringeSprite != null)
		{
			this.fringeSprite.color = global::UI.Constants.BLACK;
		}
		if (this.centreSprite != null)
		{
			this.centreSprite.color = global::UI.Constants.BLACK;
		}
	}

	// Token: 0x040016FC RID: 5884
	private int partitionId;

	// Token: 0x040016FD RID: 5885
	private int layer;

	// Token: 0x040016FE RID: 5886
	private float radius;

	// Token: 0x040016FF RID: 5887
	private float completion = 1f;

	// Token: 0x04001700 RID: 5888
	private TimerSprite.Direction timerDirection;

	// Token: 0x04001701 RID: 5889
	private FGeoSprite ringSprite;

	// Token: 0x04001702 RID: 5890
	private FGeoSprite fringeSprite;

	// Token: 0x04001703 RID: 5891
	private FGeoSprite centreSprite;

	// Token: 0x04001704 RID: 5892
	private AbstractGoTween centreSpriteTween;

	// Token: 0x04001705 RID: 5893
	private float centreSpriteAlpha = 1f;

	// Token: 0x04001706 RID: 5894
	private const float SPRITE_FADE_TIME = 1.33f;

	// Token: 0x04001707 RID: 5895
	private const float CENTRE_DIAMETER = 0.8f;

	// Token: 0x04001708 RID: 5896
	private const float FRINGE_WIDTH = 0.02f;

	// Token: 0x04001709 RID: 5897
	private const float RING_WIDTH = 0.18f;

	// Token: 0x02000328 RID: 808
	private enum Direction
	{
		// Token: 0x0400170B RID: 5899
		INCREASING,
		// Token: 0x0400170C RID: 5900
		DECREASING
	}
}
