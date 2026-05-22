using System;
using UnityEngine;

namespace UI
{
	// Token: 0x0200039E RID: 926
	public class CircleButton : HitboxButton
	{
		// Token: 0x0600261D RID: 9757 RVA: 0x000E8BA0 File Offset: 0x000E6DA0
		public CircleButton(Theme theme, ButtonContext context, int layer, int partitionId = -1, bool isMobile = false, float scale = 1f, bool useSmallCircle = true)
			: base(context)
		{
			if (partitionId == -1)
			{
				partitionId = Main.Instance.Scene.MenuGeoPartitionId;
			}
			base.TouchTolerance = 10f;
			this.ActiveRadius = (isMobile ? CircleButton.DefaultMobileActiveRadius : CircleButton.DefaultActiveRadius) * scale;
			this.InactiveRadius = (isMobile ? CircleButton.DefaultMobileInactiveRadius : CircleButton.DefaultInactiveRadius) * scale;
			this.SelectedRadius = (isMobile ? CircleButton.DefaultMobileSelectedRadius : CircleButton.DefaultSelectedRadius) * scale;
			this.OverRadius = (isMobile ? CircleButton.DefaultMobileOverRadius : CircleButton.DefaultOverRadius) * scale;
			this.circleContainer = new FContainer();
			this.AddChild(this.circleContainer);
			if (layer >= 0)
			{
				FGeo fgeo = (useSmallCircle ? GeoFactory.Instance.UnitCircleSmall : GeoFactory.Instance.UnitCircle);
				this.circle = new FInstancedGeoSprite(fgeo, partitionId, layer, FInstancedGeoShader.Standard);
				this.circleContainer.AddChild(this.circle);
			}
			this.Radius = this.ActiveRadius;
			this.theme = theme;
		}

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x0600261E RID: 9758 RVA: 0x000E8CAA File Offset: 0x000E6EAA
		// (set) Token: 0x0600261F RID: 9759 RVA: 0x000E8CB4 File Offset: 0x000E6EB4
		public float Radius
		{
			get
			{
				return this.radius;
			}
			set
			{
				if (this.radius == value)
				{
					return;
				}
				if (this.circleContainer.scale > this.Radius)
				{
					this.SnapRadius();
				}
				this.radius = value;
				base.Hitbox = new Rect(-this.radius, -this.radius, this.radius * 2f, this.radius * 2f);
				this.HandleRadiusChanged();
			}
		}

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x06002620 RID: 9760 RVA: 0x000E8D22 File Offset: 0x000E6F22
		public float Scale
		{
			get
			{
				return this.circleContainer.scale;
			}
		}

		// Token: 0x06002621 RID: 9761 RVA: 0x000E8D30 File Offset: 0x000E6F30
		public override void CancelAnimation()
		{
			if (this.circleContainer.scale != this.Radius)
			{
				this.circleContainer.scale = this.Radius;
			}
			if (this.radiusTween != null)
			{
				this.radiusTween.destroy();
				this.radiusTween = null;
			}
			if (this.circle != null && !this.circle.color.Equals(this.Color))
			{
				this.circle.color = this.Color;
			}
			if (this.colorTween != null)
			{
				this.colorTween.destroy();
				this.colorTween = null;
			}
		}

		// Token: 0x06002622 RID: 9762 RVA: 0x000E8DD4 File Offset: 0x000E6FD4
		public void SetColor(Color32 newColor, bool tween = true)
		{
			if (this.color.a == newColor.a && this.color.g == newColor.g && this.color.b == newColor.b && this.color.a == newColor.a)
			{
				return;
			}
			this.color = newColor;
			if (tween)
			{
				this.HandleColorChanged();
				return;
			}
			if (this.colorTween != null)
			{
				this.colorTween.destroy();
			}
			this.circle.color = newColor;
		}

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x06002623 RID: 9763 RVA: 0x000E8E5E File Offset: 0x000E705E
		// (set) Token: 0x06002624 RID: 9764 RVA: 0x000E8E66 File Offset: 0x000E7066
		public virtual Color32 Color
		{
			get
			{
				return this.color;
			}
			set
			{
				this.SetColor(value, true);
			}
		}

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x06002625 RID: 9765 RVA: 0x000E8E70 File Offset: 0x000E7070
		// (set) Token: 0x06002626 RID: 9766 RVA: 0x000E8E78 File Offset: 0x000E7078
		public bool IsActive
		{
			get
			{
				return this.isActive;
			}
			set
			{
				if (this.isActive == value)
				{
					return;
				}
				this.isActive = value;
				base.IsEnabled = value;
				this.UpdateRadius();
				this.HandleActiveChanged();
			}
		}

		// Token: 0x06002627 RID: 9767 RVA: 0x000E8EA0 File Offset: 0x000E70A0
		public virtual void Pulse()
		{
			float num = this.Radius;
			GoTweenConfig goTweenConfig = new GoTweenConfig();
			goTweenConfig.floatProp("scale", this.Radius * 1.2f, false);
			goTweenConfig.setEaseType(GoEaseType.BackOut);
			GoTweenConfig goTweenConfig2 = new GoTweenConfig();
			goTweenConfig2.floatProp("scale", num, false);
			goTweenConfig2.setEaseType(GoEaseType.ElasticOut);
			GoTweenFlow goTweenFlow = new GoTweenFlow();
			goTweenFlow.insert(0f, new GoTween(this.circleContainer, 0.25f, goTweenConfig, null));
			goTweenFlow.insert(0.25f, new GoTween(this.circleContainer, 0.5f, goTweenConfig2, null));
			goTweenFlow.play();
		}

		// Token: 0x06002628 RID: 9768 RVA: 0x000E8F3F File Offset: 0x000E713F
		public void SnapRadius()
		{
			if (this.radiusTween != null)
			{
				this.radiusTween.destroy();
				this.radiusTween = null;
				this.circleContainer.scale = this.Radius;
			}
		}

		// Token: 0x06002629 RID: 9769 RVA: 0x000E8F6C File Offset: 0x000E716C
		public override void HandleThemeChanged(Theme theme)
		{
			this.theme = theme;
			if (this.shadow != null)
			{
				this.shadow.HandleThemeChanged(theme);
			}
		}

		// Token: 0x0600262A RID: 9770 RVA: 0x000E8F8C File Offset: 0x000E718C
		protected virtual void HandleRadiusChanged()
		{
			if (this.radiusTween != null)
			{
				this.radiusTween.destroy();
			}
			float num;
			GoEaseType goEaseType;
			if (this.circleContainer.scale > this.Radius)
			{
				num = CircleButton.TWEEN_DURATION;
				goEaseType = GoEaseType.BackIn;
			}
			else
			{
				if (this.circleContainer.scale >= this.Radius)
				{
					return;
				}
				num = CircleButton.TWEEN_DURATION * 2f;
				goEaseType = GoEaseType.ElasticOut;
			}
			this.radiusTween = Go.to(this.circleContainer, num, new GoTweenConfig().floatProp("scale", this.Radius, false).setEaseType(goEaseType));
		}

		// Token: 0x0600262B RID: 9771 RVA: 0x000E9020 File Offset: 0x000E7220
		protected virtual void HandleColorChanged()
		{
			if (this.colorTween != null)
			{
				this.colorTween.destroy();
			}
			if (base.isVisible)
			{
				this.colorTween = Go.to(this.circle, CircleButton.TWEEN_DURATION, new GoTweenConfig().color32Prop("color", this.Color, false).setEaseType(GoEaseType.SineInOut));
				return;
			}
			this.circle.color = this.Color;
		}

		// Token: 0x0600262C RID: 9772 RVA: 0x00004B87 File Offset: 0x00002D87
		protected virtual void HandleActiveChanged()
		{
		}

		// Token: 0x0600262D RID: 9773 RVA: 0x000E908C File Offset: 0x000E728C
		public override void HandleSelectedChanged(bool isSelected)
		{
			base.HandleSelectedChanged(isSelected);
			this.UpdateRadius();
			if (isSelected)
			{
				base.MoveToFront();
			}
		}

		// Token: 0x0600262E RID: 9774 RVA: 0x000E90A4 File Offset: 0x000E72A4
		public override void HandleOverChanged(bool isOver)
		{
			this.isOver = isOver;
			this.UpdateRadius();
		}

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x0600262F RID: 9775 RVA: 0x000E90B3 File Offset: 0x000E72B3
		// (set) Token: 0x06002630 RID: 9776 RVA: 0x000E90BB File Offset: 0x000E72BB
		public float ActiveRadius { get; protected set; }

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x06002631 RID: 9777 RVA: 0x000E90C4 File Offset: 0x000E72C4
		// (set) Token: 0x06002632 RID: 9778 RVA: 0x000E90CC File Offset: 0x000E72CC
		public float InactiveRadius { get; protected set; }

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x06002633 RID: 9779 RVA: 0x000E90D5 File Offset: 0x000E72D5
		// (set) Token: 0x06002634 RID: 9780 RVA: 0x000E90DD File Offset: 0x000E72DD
		public float SelectedRadius { get; protected set; }

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x06002635 RID: 9781 RVA: 0x000E90E6 File Offset: 0x000E72E6
		// (set) Token: 0x06002636 RID: 9782 RVA: 0x000E90EE File Offset: 0x000E72EE
		public float OverRadius { get; protected set; }

		// Token: 0x06002637 RID: 9783 RVA: 0x000E90F8 File Offset: 0x000E72F8
		protected virtual void UpdateRadius()
		{
			float num = (this.IsActive ? this.ActiveRadius : this.InactiveRadius);
			if (this.IsActive)
			{
				if (base.IsSelected)
				{
					num = this.SelectedRadius;
				}
				else if (this.isOver)
				{
					num = this.OverRadius;
				}
			}
			this.Radius = num;
		}

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x06002638 RID: 9784 RVA: 0x000E914B File Offset: 0x000E734B
		// (set) Token: 0x06002639 RID: 9785 RVA: 0x000E9168 File Offset: 0x000E7368
		protected bool HasShadow
		{
			get
			{
				return this.shadow != null && !this.shadow.IsReleased;
			}
			set
			{
				if (this.HasShadow == value)
				{
					return;
				}
				if (value && this.shadow != null)
				{
					this.shadow.RemoveFromContainer();
					this.shadow = null;
				}
				if (this.shadow == null)
				{
					this.shadow = new DropShadow(this.theme, 1f, this.circle.layer);
					this.circleContainer.AddChild(this.shadow);
					this.shadow.MoveToBack();
					return;
				}
				this.shadow.Release();
			}
		}

		// Token: 0x0400199B RID: 6555
		protected FContainer circleContainer;

		// Token: 0x0400199C RID: 6556
		protected FInstancedGeoSprite circle;

		// Token: 0x0400199D RID: 6557
		private float radius;

		// Token: 0x0400199E RID: 6558
		private Color32 color;

		// Token: 0x0400199F RID: 6559
		private DropShadow shadow;

		// Token: 0x040019A0 RID: 6560
		protected bool isOver;

		// Token: 0x040019A1 RID: 6561
		private bool isActive = true;

		// Token: 0x040019A2 RID: 6562
		private GoTween radiusTween;

		// Token: 0x040019A3 RID: 6563
		private GoTween colorTween;

		// Token: 0x040019A4 RID: 6564
		protected Theme theme;

		// Token: 0x040019A5 RID: 6565
		private static float DefaultInactiveRadius = 10f;

		// Token: 0x040019A6 RID: 6566
		private static float DefaultActiveRadius = 20f;

		// Token: 0x040019A7 RID: 6567
		private static float DefaultOverRadius = 24f;

		// Token: 0x040019A8 RID: 6568
		private static float DefaultSelectedRadius = 36f;

		// Token: 0x040019A9 RID: 6569
		protected static float DefaultMobileInactiveRadius = 12f;

		// Token: 0x040019AA RID: 6570
		public static float DefaultMobileActiveRadius = 27f;

		// Token: 0x040019AB RID: 6571
		protected static float DefaultMobileOverRadius = 27f;

		// Token: 0x040019AC RID: 6572
		protected static float DefaultMobileSelectedRadius = 36f;

		// Token: 0x040019AD RID: 6573
		protected static float TWEEN_DURATION = 0.2f;
	}
}
