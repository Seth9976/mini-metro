using System;

namespace UI
{
	// Token: 0x020003DB RID: 987
	public class ScrubberHandle : CircleButton
	{
		// Token: 0x060028BF RID: 10431 RVA: 0x000FA1D4 File Offset: 0x000F83D4
		public ScrubberHandle(Theme theme, ButtonContext context, int layer)
			: base(theme, context, layer, -1, false, 1f, true)
		{
			if (this.circle != null)
			{
				this.circle.scale = 0.53f / Main.AspectRatioDelta;
				this.circle.color = Constants.BLACK;
			}
		}

		// Token: 0x060028C0 RID: 10432 RVA: 0x000FA225 File Offset: 0x000F8425
		public override void HandleThemeChanged(Theme theme)
		{
			base.HandleThemeChanged(theme);
			this.circle.color = Constants.BLACK.GetColor(theme);
		}
	}
}
