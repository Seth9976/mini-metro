using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003E2 RID: 994
	public class StatisticsCheckbox : Checkbox
	{
		// Token: 0x060028FD RID: 10493 RVA: 0x000FB184 File Offset: 0x000F9384
		public StatisticsCheckbox(Theme theme, float size, bool initialState, ButtonContext context = null)
			: base(initialState, context)
		{
			base.AudioProfile = UIAudioProfile.Statistic;
			this.theme = theme;
			FPath fpath = new FPath(true);
			float num = size * 0.5f;
			fpath.AddCircle(Vector2.zero, num, 1f);
			this.circle = new FGeoSprite(fpath.Fill(FFillType.TriangleFanMidpoint, null, true), Main.Instance.Scene.MenuGeoPartitionId, 1, null, -1, null);
			this.circle.color = (this.theme.IsDark ? this.theme.UiGreyColor.NightColor : this.theme.UiGreyColor.DayColor);
			this.AddChild(this.circle);
			this.selectedColor = Color.red;
			base.Dimensions = new Rect(-num * 1.5f, -num * 1.5f, num * 3f, num * 3f);
		}

		// Token: 0x060028FE RID: 10494 RVA: 0x000FB27C File Offset: 0x000F947C
		public void AddLabel(Label label)
		{
			this.AddChild(label);
			label.SetAnchor(1f, 0.5f);
			label.SetPosition(-25f, 0f);
			Rect dimensions = base.Dimensions;
			dimensions.xMin -= label.textRect.width + 25f;
			base.Dimensions = dimensions;
		}

		// Token: 0x060028FF RID: 10495 RVA: 0x000FB2E0 File Offset: 0x000F94E0
		public void SetSelectedColor(Color32 selectedColor)
		{
			this.selectedColor = selectedColor;
			this.UpdateColor();
		}

		// Token: 0x06002900 RID: 10496 RVA: 0x000FB2EF File Offset: 0x000F94EF
		protected override void HandleCheckedChanged(bool isChecked)
		{
			this.UpdateColor();
		}

		// Token: 0x06002901 RID: 10497 RVA: 0x000FB2F7 File Offset: 0x000F94F7
		public override void HandleThemeChanged(Theme theme)
		{
			this.theme = theme;
			this.UpdateColor();
		}

		// Token: 0x06002902 RID: 10498 RVA: 0x000FB308 File Offset: 0x000F9508
		private void UpdateColor()
		{
			if (base.IsChecked)
			{
				this.circle.color = this.selectedColor;
				return;
			}
			this.circle.color = (this.theme.IsDark ? this.theme.UiGreyColor.NightColor : this.theme.UiGreyColor.DayColor);
		}

		// Token: 0x04001C24 RID: 7204
		private FGeoSprite circle;

		// Token: 0x04001C25 RID: 7205
		private Theme theme;

		// Token: 0x04001C26 RID: 7206
		private Color32 selectedColor;

		// Token: 0x04001C27 RID: 7207
		private const float LABEL_MARGIN = 25f;
	}
}
