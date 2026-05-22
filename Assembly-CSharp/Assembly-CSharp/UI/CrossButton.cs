using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003AA RID: 938
	public class CrossButton : AnimButton
	{
		// Token: 0x060026A8 RID: 9896 RVA: 0x000ECF2C File Offset: 0x000EB12C
		public CrossButton(Theme theme, float size, int layer, ButtonContext context = null)
			: base(context)
		{
			this.icon = GeoFactory.Instance.GetCrossButton(theme, size, layer);
			this.AddChild(this.icon);
			float num = size * 0.85f;
			base.Hitbox = new Rect(-num, -num, num * 2f, num * 2f);
			this.HandleThemeChanged(theme);
		}

		// Token: 0x060026A9 RID: 9897 RVA: 0x000ECF8C File Offset: 0x000EB18C
		public override void HandleThemeChanged(Theme theme)
		{
			this.isDark = theme.IsDark;
			this.UpdateColor();
		}

		// Token: 0x060026AA RID: 9898 RVA: 0x000ECFA0 File Offset: 0x000EB1A0
		private void UpdateColor()
		{
			CircadianColor circadianColor = (base.IsEnabled ? Constants.BLACK : Constants.DIM_GREY);
			Color32 color = (this.isDark ? circadianColor.NightColor : circadianColor.DayColor);
			Color32 color2 = (this.isDark ? Constants.WHITE.NightColor : Constants.WHITE.DayColor);
			(this.icon.GetChildAt(0) as FGeoSprite).color = color;
			(this.icon.GetChildAt(1) as FInstancedGeoSprite).color = color2;
		}

		// Token: 0x04001A38 RID: 6712
		private FContainer icon;

		// Token: 0x04001A39 RID: 6713
		private bool isDark;
	}
}
