using System;
using UI;
using UnityEngine;

// Token: 0x020001AD RID: 429
public abstract class AssetButton : AssetToolbarButton
{
	// Token: 0x06001388 RID: 5000 RVA: 0x00074664 File Offset: 0x00072864
	public AssetButton(AssetToolbar toolbar, Game game, AssetType type, ButtonContext context, bool showCount = true)
		: base(toolbar, context, false)
	{
		base.AudioProfile = UIAudioProfile.Asset;
		this.type = type;
		this.iconType = type;
		if (this.iconType == AssetType.Crossing && game.City != null && game.City.Definition.CrossingStyle == CrossingStyle.Bridge)
		{
			this.iconType = AssetType.Bridge;
		}
		this.icon = GeoFactory.Instance.GetAssetIcon(this.iconType, 1f, global::UI.Constants.WHITE, Main.Instance.Scene.MenuGeoPartitionId, 1);
		if (this.icon != null)
		{
			this.circleContainer.AddChild(this.icon);
		}
		if (AssetButton.OutlineGeo == null)
		{
			FPath fpath = new FPath(true);
			fpath.AddCircle(Vector2.zero, 1f, 1f);
			AssetButton.OutlineGeo = fpath.Stroke(new FSolidBrush(0.13020833f, -1f, -1f), FStrokePosition.INNER, true, 0f, null, FStrokeAlphaFringeGeneration.All);
		}
		this.outline = new FInstancedGeoSprite(AssetButton.OutlineGeo, Main.Instance.Scene.MenuGeoPartitionId, 1, FInstancedGeoShader.Standard);
		this.logicalCount = -1;
		this.Count = game.AssetDatabase.GetAvailableAssets(this.type);
		this.showCount = showCount;
		this.BuildExtraGeometry(game);
		this.HandleThemeChanged(game.City.Theme);
	}

	// Token: 0x06001389 RID: 5001 RVA: 0x000747BA File Offset: 0x000729BA
	public override void Restart()
	{
		this.logicalCount = -1;
		base.Restart();
	}

	// Token: 0x0600138A RID: 5002 RVA: 0x000747C9 File Offset: 0x000729C9
	public override void Update(TimeInterval time)
	{
		base.Update(time);
		if (this.isCountDirty)
		{
			this.UpdateCount();
			this.isCountDirty = false;
		}
	}

	// Token: 0x17000597 RID: 1431
	// (get) Token: 0x0600138B RID: 5003 RVA: 0x000747E7 File Offset: 0x000729E7
	public AssetType Type
	{
		get
		{
			return this.type;
		}
	}

	// Token: 0x0600138C RID: 5004 RVA: 0x000747EF File Offset: 0x000729EF
	public void AlertToPosition(Vector2 position)
	{
		this.alertOnNextUse = true;
		this.alertPosition = position;
	}

	// Token: 0x0600138D RID: 5005 RVA: 0x000747FF File Offset: 0x000729FF
	public void SnapCount(int newCount)
	{
		this.logicalCount = -1;
		this.Count = newCount;
	}

	// Token: 0x17000598 RID: 1432
	// (get) Token: 0x0600138E RID: 5006 RVA: 0x0007480F File Offset: 0x00072A0F
	// (set) Token: 0x0600138F RID: 5007 RVA: 0x00074817 File Offset: 0x00072A17
	public int Count
	{
		get
		{
			return this.logicalCount;
		}
		set
		{
			if (this.logicalCount == value)
			{
				return;
			}
			this.isTweeningCountUpdate = this.logicalCount >= 0;
			this.logicalCount = value;
			if (!base.IsFrozen)
			{
				this.isCountDirty = true;
			}
		}
	}

	// Token: 0x17000599 RID: 1433
	// (get) Token: 0x06001390 RID: 5008 RVA: 0x0007484B File Offset: 0x00072A4B
	public int VisibleCount
	{
		get
		{
			return this.visualCount;
		}
	}

	// Token: 0x1700059A RID: 1434
	// (get) Token: 0x06001391 RID: 5009 RVA: 0x00074853 File Offset: 0x00072A53
	// (set) Token: 0x06001392 RID: 5010 RVA: 0x0007485B File Offset: 0x00072A5B
	public bool IsAssetReserved
	{
		get
		{
			return this.isAssetReserved;
		}
		set
		{
			if (this.isAssetReserved == value)
			{
				return;
			}
			this.isAssetReserved = value;
			this.isCountDirty = true;
		}
	}

	// Token: 0x06001393 RID: 5011 RVA: 0x00074875 File Offset: 0x00072A75
	public override void HandleThemeChanged(Theme theme)
	{
		base.HandleThemeChanged(theme);
		this.UpdateColor();
		this.outline.color = theme.UiGreyColor;
	}

	// Token: 0x06001394 RID: 5012 RVA: 0x00004B87 File Offset: 0x00002D87
	protected override void HandleAlertChanged(bool alerting)
	{
	}

	// Token: 0x06001395 RID: 5013
	protected abstract void UpdateColor();

	// Token: 0x06001396 RID: 5014 RVA: 0x0007489A File Offset: 0x00072A9A
	public override string ToString()
	{
		return string.Format("[AssetButton: Type={0}, Count={1}]", this.Type, this.Count);
	}

	// Token: 0x06001397 RID: 5015 RVA: 0x000748BC File Offset: 0x00072ABC
	protected override void UpdateRadius()
	{
		float num = base.ActiveRadius;
		if (base.IsActive && base.IsOver)
		{
			num = base.OverRadius;
		}
		base.Radius = num;
	}

	// Token: 0x1700059B RID: 1435
	// (get) Token: 0x06001398 RID: 5016 RVA: 0x000748EE File Offset: 0x00072AEE
	public override Vector2 NewAssetPosition
	{
		get
		{
			return this.toolbar.GetGlobalButtonPosition(base.GetPosition());
		}
	}

	// Token: 0x06001399 RID: 5017 RVA: 0x00074901 File Offset: 0x00072B01
	protected override void HandleFrozenChanged(bool isFrozen)
	{
		if (!isFrozen)
		{
			this.isCountDirty = true;
		}
	}

	// Token: 0x0600139A RID: 5018 RVA: 0x0007490D File Offset: 0x00072B0D
	protected override bool ContainsPoint(Vector2 point)
	{
		return base.ContainsPoint(point - this.circleContainer.GetPosition());
	}

	// Token: 0x0600139B RID: 5019 RVA: 0x00004B87 File Offset: 0x00002D87
	protected virtual void BuildExtraGeometry(Game game)
	{
	}

	// Token: 0x0600139C RID: 5020
	protected abstract void UpdateCount();

	// Token: 0x04000B87 RID: 2951
	protected AssetType type;

	// Token: 0x04000B88 RID: 2952
	protected AssetType iconType;

	// Token: 0x04000B89 RID: 2953
	protected int visualCount;

	// Token: 0x04000B8A RID: 2954
	protected int logicalCount;

	// Token: 0x04000B8B RID: 2955
	protected bool isAssetReserved;

	// Token: 0x04000B8C RID: 2956
	protected FInstancedGeoSprite icon;

	// Token: 0x04000B8D RID: 2957
	protected FInstancedGeoSprite outline;

	// Token: 0x04000B8E RID: 2958
	private bool isCountDirty;

	// Token: 0x04000B8F RID: 2959
	protected bool isTweeningCountUpdate;

	// Token: 0x04000B90 RID: 2960
	private static FGeo OutlineGeo;

	// Token: 0x04000B91 RID: 2961
	protected bool showCount;

	// Token: 0x04000B92 RID: 2962
	protected bool alertOnNextUse;

	// Token: 0x04000B93 RID: 2963
	protected Vector2 alertPosition;
}
