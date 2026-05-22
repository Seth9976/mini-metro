using System;
using Metro;
using UnityEngine;

// Token: 0x0200011D RID: 285
public abstract class LinkError
{
	// Token: 0x17000328 RID: 808
	// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x000483CC File Offset: 0x000465CC
	// (set) Token: 0x06000BF8 RID: 3064 RVA: 0x000483D4 File Offset: 0x000465D4
	public Link Link { get; set; }

	// Token: 0x06000BF9 RID: 3065 RVA: 0x000483DD File Offset: 0x000465DD
	protected LinkError(AssetType relatedAssetType = AssetType.None, float visibilityDelay = 0f)
	{
		this.isVisible = false;
		this.visibilityDelay = visibilityDelay;
		this.assetType = relatedAssetType;
	}

	// Token: 0x06000BFA RID: 3066 RVA: 0x00048410 File Offset: 0x00046610
	public void Release()
	{
		if (this.buster != null)
		{
			this.buster.Release();
			this.buster = null;
		}
	}

	// Token: 0x06000BFB RID: 3067 RVA: 0x0004842C File Offset: 0x0004662C
	public void Show(City city)
	{
		if (this.isVisible)
		{
			return;
		}
		this.isActive = true;
		this.isVisible = true;
		this.visibilityTimer = this.visibilityDelay;
		global::Metro.Debug.Log("Showing error {0}, station {1} on frame {2}", new object[]
		{
			base.GetType(),
			this.Station,
			Time.frameCount
		});
	}

	// Token: 0x06000BFC RID: 3068 RVA: 0x0004848C File Offset: 0x0004668C
	public void Hide(City city)
	{
		this.isActive = false;
		if (!this.isVisible)
		{
			return;
		}
		this.isVisible = false;
		if (this.buster != null)
		{
			this.buster.Release();
			this.buster = null;
		}
		if (this.assetType != AssetType.None)
		{
			city.Game.HudScreen.AssetPanel.SetAssetAlert(this.assetType, false);
		}
		this.OnHide(city);
		global::Metro.Debug.Log("Hiding error {0}, station {1} on frame {2}", new object[]
		{
			base.GetType(),
			this.Station,
			Time.frameCount
		});
	}

	// Token: 0x06000BFD RID: 3069 RVA: 0x00048524 File Offset: 0x00046724
	public void Update()
	{
		this.UpdatePosition();
	}

	// Token: 0x06000BFE RID: 3070 RVA: 0x0004852C File Offset: 0x0004672C
	public bool Update(City city, TimeInterval time)
	{
		if (this.isVisible)
		{
			if (this.visibilityTimer >= 0f)
			{
				this.visibilityTimer -= time.Delta;
				if (this.visibilityTimer <= 0f)
				{
					this.visibilityTimer = -1f;
					this.DoShow(city);
				}
			}
			if (this.tweenTime >= 0f)
			{
				this.tweenTime += time.Delta;
				if (this.tweenTime < 0.25f)
				{
					float num = GoEaseSinusoidal.EaseIn(this.tweenTime, 0f, 1f, 0.25f);
					if (this.buster != null)
					{
						this.buster.Scale = num;
						this.buster.Alpha = (int)(num * 255f);
					}
					this.UpdatePosition();
				}
				else
				{
					if (this.buster != null)
					{
						this.buster.Alpha = 255;
					}
					if (this.tweenTime < 0.32f)
					{
						float num2 = GoEaseSinusoidal.EaseOut(this.tweenTime - 0.25f, 1f, 0.5f, 0.07f);
						if (this.buster != null)
						{
							this.buster.Scale = num2;
						}
					}
					else if (this.tweenTime < 0.82f)
					{
						float num3 = GoEaseElastic.EaseOut(this.tweenTime - 0.32f, 1.5f, -0.5f, 0.5f);
						if (this.buster != null)
						{
							this.buster.Scale = num3;
						}
					}
					else
					{
						this.tweenTime = -1f;
					}
				}
			}
			return true;
		}
		return this.IsActive;
	}

	// Token: 0x06000BFF RID: 3071 RVA: 0x000486B3 File Offset: 0x000468B3
	public void Update(LinkError error)
	{
		this.station = error.station;
		this.position = error.position;
		this.UpdatePosition();
	}

	// Token: 0x06000C00 RID: 3072 RVA: 0x000486D3 File Offset: 0x000468D3
	public void Pulse()
	{
		bool flag = this.isVisible;
	}

	// Token: 0x17000329 RID: 809
	// (get) Token: 0x06000C01 RID: 3073 RVA: 0x000486DC File Offset: 0x000468DC
	// (set) Token: 0x06000C02 RID: 3074 RVA: 0x000486E4 File Offset: 0x000468E4
	public bool IsActive
	{
		get
		{
			return this.isActive;
		}
		set
		{
			this.isActive = value;
		}
	}

	// Token: 0x1700032A RID: 810
	// (get) Token: 0x06000C03 RID: 3075 RVA: 0x000486ED File Offset: 0x000468ED
	public bool IsVisible
	{
		get
		{
			return this.isVisible;
		}
	}

	// Token: 0x1700032B RID: 811
	// (get) Token: 0x06000C04 RID: 3076 RVA: 0x000486F5 File Offset: 0x000468F5
	public Station Station
	{
		get
		{
			return this.station;
		}
	}

	// Token: 0x1700032C RID: 812
	// (get) Token: 0x06000C05 RID: 3077 RVA: 0x000486FD File Offset: 0x000468FD
	public virtual Vector2 Position
	{
		get
		{
			if (this.station != null)
			{
				return this.station.Position;
			}
			return this.position;
		}
	}

	// Token: 0x06000C06 RID: 3078 RVA: 0x00048719 File Offset: 0x00046919
	public void HandleThemeChanged(Theme theme)
	{
		if (this.buster != null)
		{
			this.buster.HandleThemeChanged(theme);
		}
	}

	// Token: 0x1700032D RID: 813
	// (get) Token: 0x06000C07 RID: 3079 RVA: 0x0004872F File Offset: 0x0004692F
	protected virtual Vector2 PositionOffset
	{
		get
		{
			return new Vector2(20f, 0f);
		}
	}

	// Token: 0x06000C08 RID: 3080 RVA: 0x00004B87 File Offset: 0x00002D87
	protected virtual void OnShow(City city)
	{
	}

	// Token: 0x06000C09 RID: 3081 RVA: 0x00004B87 File Offset: 0x00002D87
	protected virtual void OnHide(City city)
	{
	}

	// Token: 0x06000C0A RID: 3082 RVA: 0x00048740 File Offset: 0x00046940
	private void DoShow(City city)
	{
		if (this.assetType != AssetType.None)
		{
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateEvent(AudioSystem.Instance.DspTime, (AudioEventType)((ulong)int.MinValue), city.Clock, city.GetPan(this.Position), 1f, null, -1f));
		}
		if (this.buster == null)
		{
			this.buster = new BusterSprite(city);
		}
		this.buster.Scale = 0f;
		if (this.assetType != AssetType.None)
		{
			city.Game.HudScreen.AssetPanel.SetAssetAlert(this.assetType, true);
		}
		this.UpdatePosition();
		this.OnShow(city);
		this.tweenTime = 0f;
	}

	// Token: 0x06000C0B RID: 3083 RVA: 0x000487F4 File Offset: 0x000469F4
	private void UpdatePosition()
	{
		Vector2 vector = this.Position;
		if (this.buster != null)
		{
			this.buster.SetPosition(vector);
		}
	}

	// Token: 0x0400067B RID: 1659
	protected Station station;

	// Token: 0x0400067C RID: 1660
	protected Vector2 position;

	// Token: 0x0400067D RID: 1661
	private bool isActive;

	// Token: 0x0400067E RID: 1662
	private bool isVisible;

	// Token: 0x0400067F RID: 1663
	private const float DEFAULT_VISIBILITY_DELAY = 0f;

	// Token: 0x04000680 RID: 1664
	private float visibilityDelay;

	// Token: 0x04000681 RID: 1665
	private float visibilityTimer = -1f;

	// Token: 0x04000682 RID: 1666
	private BusterSprite buster;

	// Token: 0x04000683 RID: 1667
	private FGeoSprite errorCircle;

	// Token: 0x04000684 RID: 1668
	private FGeoSprite errorBar;

	// Token: 0x04000685 RID: 1669
	private AssetType assetType;

	// Token: 0x04000686 RID: 1670
	private float tweenTime = -1f;
}
