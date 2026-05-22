using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003C1 RID: 961
	public class OutlineIconCheckbox : Checkbox
	{
		// Token: 0x060027A6 RID: 10150 RVA: 0x000F4A54 File Offset: 0x000F2C54
		public OutlineIconCheckbox(Theme theme, Icon onIcon, Icon offIcon, float size, bool initialState, ButtonContext context = null, int layer = 1)
			: base(initialState, context)
		{
			this.theme = theme;
			float num = size * 0.85f;
			this.innerCircle = new FInstancedGeoSprite(GeoFactory.Instance.UnitCircleSmall, Main.Instance.Scene.MenuGeoPartitionId, layer, FInstancedGeoShader.Standard);
			this.innerCircle.scale = num * 0.85f;
			this.outerCircle = new FInstancedGeoSprite(GeoFactory.Instance.UnitCircleSmall, Main.Instance.Scene.MenuGeoPartitionId, layer, FInstancedGeoShader.Standard);
			this.outerCircle.scale = num;
			FContainer fcontainer = new FContainer();
			fcontainer.AddChild(this.outerCircle);
			fcontainer.AddChild(this.innerCircle);
			this.tickIcon = onIcon;
			this.crossIcon = offIcon;
			fcontainer.AddChild(this.tickIcon);
			fcontainer.AddChild(this.crossIcon);
			this.AddChild(fcontainer);
			if (base.IsChecked)
			{
				this.crossIcon.isVisible = false;
			}
			else
			{
				this.tickIcon.isVisible = false;
			}
			base.Dimensions = new Rect(-num, -num, num * 2f, num * 2f);
			this.HandleThemeChanged(theme);
			this.overrideAlpha = base.alpha;
		}

		// Token: 0x060027A7 RID: 10151 RVA: 0x000F4B84 File Offset: 0x000F2D84
		public void AddLabel(Label label)
		{
			this.AddChild(label);
			Rect dimensions = base.Dimensions;
			dimensions.xMax = Mathf.Max(dimensions.xMax, label.x + label.textRect.xMax);
			dimensions.xMin = Mathf.Min(dimensions.xMin, label.x + label.textRect.xMin);
			base.Dimensions = dimensions;
		}

		// Token: 0x060027A8 RID: 10152 RVA: 0x000F4BF8 File Offset: 0x000F2DF8
		protected override void HandleCheckedChanged(bool isChecked)
		{
			this.tickIcon.isVisible = isChecked;
			this.crossIcon.isVisible = !isChecked;
			this.outerCircle.alpha = (base.IsChecked ? 255 : base.alpha);
			this.UpdateColor();
		}

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x060027A9 RID: 10153 RVA: 0x000F4C46 File Offset: 0x000F2E46
		// (set) Token: 0x060027AA RID: 10154 RVA: 0x000F4C4E File Offset: 0x000F2E4E
		public override int Alpha
		{
			get
			{
				return this.overrideAlpha;
			}
			set
			{
				this.overrideAlpha = value;
				this.SetAlpha(this.overrideAlpha);
			}
		}

		// Token: 0x060027AB RID: 10155 RVA: 0x000F4C63 File Offset: 0x000F2E63
		public override void HandleThemeChanged(Theme theme)
		{
			this.theme = theme;
			this.UpdateColor();
		}

		// Token: 0x060027AC RID: 10156 RVA: 0x000F4C72 File Offset: 0x000F2E72
		protected override void HandleEnabledChanged(bool isEnabled)
		{
			this.UpdateColor();
		}

		// Token: 0x060027AD RID: 10157 RVA: 0x000F4C7C File Offset: 0x000F2E7C
		private void SetAlpha(int newAlpha)
		{
			this.outerCircle.alpha = (base.IsChecked ? newAlpha : base.alpha);
			this.crossIcon.BackgroundAlpha = newAlpha;
			this.tickIcon.BackgroundAlpha = newAlpha;
			this.innerCircle.alpha = base.alpha;
		}

		// Token: 0x060027AE RID: 10158 RVA: 0x000F4CD0 File Offset: 0x000F2ED0
		private void UpdateColor()
		{
			CircadianColor circadianColor = (base.IsEnabled ? Constants.BLACK : Constants.DIM_GREY);
			CircadianColor circadianColor2 = (base.IsEnabled ? Constants.WHITE : this.theme.UiGreyColor);
			Color32 color = (this.theme.IsDark ? circadianColor.NightColor : circadianColor.DayColor);
			Color32 color2 = (this.theme.IsDark ? circadianColor2.NightColor : circadianColor2.DayColor);
			this.tickIcon.Color = circadianColor;
			this.crossIcon.Color = circadianColor2;
			this.tickIcon.SecondaryColor = (base.IsChecked ? circadianColor2 : circadianColor);
			this.crossIcon.SecondaryColor = (base.IsChecked ? circadianColor2 : circadianColor);
			this.tickIcon.UpdateColor();
			this.crossIcon.UpdateColor();
			this.outerCircle.color = color;
			this.innerCircle.color = (base.IsChecked ? color2 : color);
		}

		// Token: 0x04001B5E RID: 7006
		private Icon tickIcon;

		// Token: 0x04001B5F RID: 7007
		private Icon crossIcon;

		// Token: 0x04001B60 RID: 7008
		private FInstancedGeoSprite innerCircle;

		// Token: 0x04001B61 RID: 7009
		private FInstancedGeoSprite outerCircle;

		// Token: 0x04001B62 RID: 7010
		private Theme theme;

		// Token: 0x04001B63 RID: 7011
		private int overrideAlpha;

		// Token: 0x04001B64 RID: 7012
		private const float OUTLINE_SCALE_MULTIPLIER = 0.85f;
	}
}
