using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003E4 RID: 996
	public class TickButton : AnimButton
	{
		// Token: 0x0600290C RID: 10508 RVA: 0x000FB704 File Offset: 0x000F9904
		public TickButton(Theme theme, float size, int layer, ButtonContext context = null)
			: base(context)
		{
			this.icon = GeoFactory.Instance.GetTickButton(theme, size, layer);
			this.AddChild(this.icon);
			float num = size * 0.85f;
			base.Hitbox = new Rect(-num, -num, num * 2f, num * 2f);
			this.HandleThemeChanged(theme);
		}

		// Token: 0x0600290D RID: 10509 RVA: 0x000FB764 File Offset: 0x000F9964
		public override void HandleThemeChanged(Theme theme)
		{
			this.isDark = theme.IsDark;
			this.UpdateColor();
		}

		// Token: 0x0600290E RID: 10510 RVA: 0x000FB778 File Offset: 0x000F9978
		private void UpdateColor()
		{
			CircadianColor circadianColor = (base.IsEnabled ? Constants.BLACK : Constants.DIM_GREY);
			Color32 color = (this.isDark ? circadianColor.NightColor : circadianColor.DayColor);
			(this.icon.GetChildAt(0) as FGeoSprite).color = color;
			(this.icon.GetChildAt(1) as FGeoSprite).color = color;
		}

		// Token: 0x04001C33 RID: 7219
		private FContainer icon;

		// Token: 0x04001C34 RID: 7220
		private bool isDark;
	}
}
