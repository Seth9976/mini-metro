using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003B4 RID: 948
	public class IconButton : AnimButton
	{
		// Token: 0x0600270F RID: 9999 RVA: 0x000F0288 File Offset: 0x000EE488
		public IconButton(Icon icon, float touchTolerance, ButtonContext context = null)
			: base(context)
		{
			base.TouchTolerance = touchTolerance;
			this.icon = icon;
			if (this.icon.Size <= 0f)
			{
				global::Font font = (Main.IsMobile ? FontDatabase.Helvetica90Bold : FontDatabase.Helvetica45Bold);
				this.icon.Size = font.GetFFont(LocaleDatabase.Instance.FallbackLocale).lineHeight;
			}
			this.AddChild(this.icon);
			this.dimensions = new Rect(this.icon.Size * -0.5f, this.icon.Size * -0.5f, this.icon.Size, icon.Size);
			base.Hitbox = this.Dimensions;
		}

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x06002710 RID: 10000 RVA: 0x000F0346 File Offset: 0x000EE546
		public Rect Dimensions
		{
			get
			{
				return this.dimensions;
			}
		}

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x06002711 RID: 10001 RVA: 0x000F034E File Offset: 0x000EE54E
		// (set) Token: 0x06002712 RID: 10002 RVA: 0x000F035B File Offset: 0x000EE55B
		public float IconScale
		{
			get
			{
				return this.icon.scale;
			}
			set
			{
				this.icon.scale = value;
			}
		}

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x06002713 RID: 10003 RVA: 0x000F0369 File Offset: 0x000EE569
		// (set) Token: 0x06002714 RID: 10004 RVA: 0x000F0376 File Offset: 0x000EE576
		public CircadianColor Color
		{
			get
			{
				return this.icon.Color;
			}
			set
			{
				this.icon.Color = value;
			}
		}

		// Token: 0x06002715 RID: 10005 RVA: 0x000F0384 File Offset: 0x000EE584
		public override void HandleThemeChanged(Theme theme)
		{
			this.icon.HandleThemeChanged(theme);
		}

		// Token: 0x06002716 RID: 10006 RVA: 0x000F0392 File Offset: 0x000EE592
		public override string ToString()
		{
			return string.Format("[IconButton]", Array.Empty<object>());
		}

		// Token: 0x06002717 RID: 10007 RVA: 0x000F03A3 File Offset: 0x000EE5A3
		protected override void HandleEnabledChanged(bool isEnabled)
		{
			this.icon.Color = (isEnabled ? Constants.BLACK : Constants.DIM_GREY);
		}

		// Token: 0x04001AC5 RID: 6853
		private Icon icon;

		// Token: 0x04001AC6 RID: 6854
		private Rect dimensions;
	}
}
