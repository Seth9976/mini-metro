using System;
using UI;
using UnityEngine;

// Token: 0x020001D9 RID: 473
public class StackedAssetButton : AssetButton
{
	// Token: 0x1700061B RID: 1563
	// (get) Token: 0x06001608 RID: 5640 RVA: 0x00085D57 File Offset: 0x00083F57
	private float StackOffset
	{
		get
		{
			if (!this.showCount)
			{
				return 0f;
			}
			return 12f * Main.AspectRatioDelta;
		}
	}

	// Token: 0x06001609 RID: 5641 RVA: 0x00085D72 File Offset: 0x00083F72
	public StackedAssetButton(AssetToolbar toolbar, Game game, AssetType type, ButtonContext context, bool showCount = false)
		: base(toolbar, game, type, context, showCount)
	{
	}

	// Token: 0x0600160A RID: 5642 RVA: 0x00085D90 File Offset: 0x00083F90
	public override void Update(TimeInterval time)
	{
		base.Update(time);
		for (int i = 0; i < this.stack.Length; i++)
		{
			this.stack[i].Update(time);
		}
		if (!this.showCount && this.wasReservedAssetApplied)
		{
			base.Thump();
			this.wasReservedAssetApplied = false;
		}
	}

	// Token: 0x0600160B RID: 5643 RVA: 0x00085DE4 File Offset: 0x00083FE4
	public override void HideCount()
	{
		this.showCount = false;
		StackedAssetButton.StackedAsset[] array = this.stack;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetPosition(Vector2.zero);
		}
	}

	// Token: 0x0600160C RID: 5644 RVA: 0x00085E1C File Offset: 0x0008401C
	public override void ShowCount()
	{
		this.showCount = true;
		for (int i = 0; i < this.stack.Length; i++)
		{
			this.stack[i].SetPosition(Vector2.zero + Vector2.right * (float)i * this.StackOffset);
		}
		this.UpdateCount();
	}

	// Token: 0x0600160D RID: 5645 RVA: 0x00085E78 File Offset: 0x00084078
	public override void HandleThemeChanged(Theme theme)
	{
		base.HandleThemeChanged(theme);
		for (int i = 0; i < this.stack.Length; i++)
		{
			this.stack[i].HandleThemeChanged();
		}
	}

	// Token: 0x0600160E RID: 5646 RVA: 0x00085EAC File Offset: 0x000840AC
	protected override void BuildExtraGeometry(Game game)
	{
		for (int i = 0; i < this.stack.Length; i++)
		{
			StackedAssetButton.StackedAsset stackedAsset = new StackedAssetButton.StackedAsset(this.iconType, game.City.Theme, base.ActiveRadius);
			stackedAsset.SetPosition(this.toolbar.Direction * this.StackOffset * (float)i);
			this.stack[i] = stackedAsset;
		}
	}

	// Token: 0x0600160F RID: 5647 RVA: 0x00085F15 File Offset: 0x00084115
	public override string ToString()
	{
		return string.Format("[StackedAssetButton: Type={0}, Count={1}]", base.Type, base.Count);
	}

	// Token: 0x1700061C RID: 1564
	// (get) Token: 0x06001610 RID: 5648 RVA: 0x00085F38 File Offset: 0x00084138
	public override Vector2 NewAssetPosition
	{
		get
		{
			return this.toolbar.GetGlobalButtonPosition(base.GetPosition() + this.toolbar.Direction * this.StackOffset * (float)Mathf.Max(0, Mathf.Min(base.Count, 4) - 1));
		}
	}

	// Token: 0x06001611 RID: 5649 RVA: 0x00085F8C File Offset: 0x0008418C
	protected override void UpdateCount()
	{
		this.wasReservedAssetApplied = false;
		if ((base.Count < this.visualCount || !this.showCount) && this.isAssetReserved)
		{
			this.isAssetReserved = false;
			this.wasReservedAssetApplied = true;
		}
		int num = Mathf.Min(base.Count - 1, this.stack.Length - 1);
		for (int i = 0; i < num; i++)
		{
			StackedAssetButton.StackedAsset stackedAsset = this.stack[i];
			stackedAsset.RemoveFromContainer();
			this.AddChild(stackedAsset);
			stackedAsset.scale = base.ActiveRadius;
			stackedAsset.Depth = num - i;
			Go.killAllTweensWithTarget(stackedAsset);
			bool flag = i < this.visualCount;
			if (this.showCount && this.isTweeningCountUpdate && !flag)
			{
				stackedAsset.Thump();
			}
		}
		if (base.Count > 1 || (base.Count == 1 && !base.IsAssetReserved))
		{
			this.outline.RemoveFromContainer();
			if (base.IsAssetReserved)
			{
				this.circleContainer.RemoveFromContainer();
				base.HasShadow = false;
			}
			else
			{
				bool flag2 = this.circleContainer.container == null || this.circle.container == null;
				this.circleContainer.SetPosition(this.toolbar.Direction * (float)num * this.StackOffset);
				this.circleContainer.AddChildAtStart(this.circle);
				this.circleContainer.RemoveFromContainer();
				this.AddChild(this.circleContainer);
				base.HasShadow = !Asset.IsPassive(this.type);
				if (this.showCount && this.isTweeningCountUpdate && ((flag2 && !this.wasReservedAssetApplied) || base.Count > this.visualCount))
				{
					base.Thump();
				}
			}
		}
		else
		{
			this.circleContainer.SetPosition(Vector2.zero);
			this.circle.RemoveFromContainer();
			this.circleContainer.AddChild(this.outline);
			base.HasShadow = false;
		}
		int num2 = base.Count;
		if (base.IsAssetReserved)
		{
			num2--;
		}
		else if (this.wasReservedAssetApplied)
		{
			num2++;
		}
		if (num2 < this.visualCount)
		{
			int num3 = num2;
			while (num3 < this.stack.Length && num3 < this.visualCount)
			{
				StackedAssetButton.StackedAsset stackedAsset2 = this.stack[num3];
				stackedAsset2.RemoveFromContainer();
				if (this.isTweeningCountUpdate)
				{
					if (this.alertOnNextUse)
					{
						new AnimatedAssetCircle(this.toolbar.Game, this, this.alertPosition);
						this.alertOnNextUse = false;
					}
					else
					{
						this.AddChild(stackedAsset2);
						stackedAsset2.scale = base.ActiveRadius;
						stackedAsset2.Depth = 0;
						stackedAsset2.ScaleOut(0.3f, 0f);
					}
				}
				num3++;
			}
			for (int j = this.visualCount; j < this.stack.Length; j++)
			{
				this.stack[j].RemoveFromContainer();
			}
		}
		base.IsActive = base.Count > 0 && !Asset.IsPassive(this.type);
		this.UpdateColor();
		this.visualCount = base.Count;
	}

	// Token: 0x06001612 RID: 5650 RVA: 0x00086298 File Offset: 0x00084498
	protected override void UpdateColor()
	{
		Color32 color = (Asset.IsPassive(this.type) ? this.theme.UiGreyColor : global::UI.Constants.BLACK.GetColor(this.theme));
		Color32 color2 = global::UI.Constants.WHITE.GetColor(this.theme);
		if (base.Count == 0 || (base.Count == 1 && base.IsAssetReserved))
		{
			color = this.theme.BackgroundColor;
			color2 = this.theme.UiGreyColor;
		}
		this.Color = color;
		if (this.icon != null)
		{
			this.icon.color = color2;
		}
	}

	// Token: 0x04000D1B RID: 3355
	private const int MaxStackCount = 4;

	// Token: 0x04000D1C RID: 3356
	private const float DefaultStackOffset = 12f;

	// Token: 0x04000D1D RID: 3357
	private StackedAssetButton.StackedAsset[] stack = new StackedAssetButton.StackedAsset[4];

	// Token: 0x04000D1E RID: 3358
	private bool wasReservedAssetApplied;

	// Token: 0x020001DA RID: 474
	public class StackedAsset : FContainer
	{
		// Token: 0x06001613 RID: 5651 RVA: 0x0008633C File Offset: 0x0008453C
		public StackedAsset(AssetType type, Theme theme, float defaultScale)
		{
			this.theme = theme;
			this.circle = new FInstancedGeoSprite(GeoFactory.Instance.UnitCircleSmall, Main.Instance.Scene.MenuGeoPartitionId, 1, FInstancedGeoShader.Standard);
			this.AddChild(this.circle);
			this.type = type;
			this.icon = GeoFactory.Instance.GetAssetIcon(type, 1f, global::UI.Constants.WHITE, Main.Instance.Scene.MenuGeoPartitionId, 1);
			if (this.icon != null)
			{
				this.AddChild(this.icon);
			}
			this.z = 0;
			base.scale = defaultScale;
			this.alertAnimator = new PulseAnimator(this);
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06001614 RID: 5652 RVA: 0x000863ED File Offset: 0x000845ED
		// (set) Token: 0x06001615 RID: 5653 RVA: 0x000863F5 File Offset: 0x000845F5
		public int Depth
		{
			get
			{
				return this.z;
			}
			set
			{
				if (this.z == value)
				{
					return;
				}
				this.z = value;
				this.UpdateColor();
			}
		}

		// Token: 0x06001616 RID: 5654 RVA: 0x0008640E File Offset: 0x0008460E
		public void Thump()
		{
			if (!this.alertAnimator.IsPulsing)
			{
				this.alertAnimator.Start(PulseAnimator.PlayMode.Now, 1);
			}
		}

		// Token: 0x06001617 RID: 5655 RVA: 0x0008642B File Offset: 0x0008462B
		public void HandleThemeChanged()
		{
			this.UpdateColor();
		}

		// Token: 0x06001618 RID: 5656 RVA: 0x00086433 File Offset: 0x00084633
		public void Update(TimeInterval time)
		{
			this.alertAnimator.Update(time.UnsyncedDelta);
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x00086448 File Offset: 0x00084648
		private void UpdateColor()
		{
			Color color = (Asset.IsPassive(this.type) ? this.theme.UiGreyColor : global::UI.Constants.BLACK.GetColor(this.theme));
			Color color2 = this.theme.BackgroundColor;
			float num = global::UI.Constants.STACKED_ASSET_ALPHA[this.z];
			Color32 color3 = color * num + color2 * (1f - num);
			this.circle.color = color3;
			if (this.icon != null)
			{
				this.icon.color = global::UI.Constants.WHITE;
			}
		}

		// Token: 0x04000D1F RID: 3359
		private AssetType type;

		// Token: 0x04000D20 RID: 3360
		private FInstancedGeoSprite circle;

		// Token: 0x04000D21 RID: 3361
		private FInstancedGeoSprite icon;

		// Token: 0x04000D22 RID: 3362
		private int z;

		// Token: 0x04000D23 RID: 3363
		private Theme theme;

		// Token: 0x04000D24 RID: 3364
		private PulseAnimator alertAnimator;
	}
}
