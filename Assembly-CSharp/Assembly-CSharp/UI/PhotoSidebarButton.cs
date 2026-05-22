using System;

namespace UI
{
	// Token: 0x020003C9 RID: 969
	public class PhotoSidebarButton : IconCircleButton
	{
		// Token: 0x060027FF RID: 10239 RVA: 0x000F73BC File Offset: 0x000F55BC
		public PhotoSidebarButton(Theme theme, Icon.Type icon, float size, bool isRadio = false)
			: base(theme, icon, Constants.WHITE, null, true, 1, size, 2.2f)
		{
			base.SelectedRadius = base.OverRadius;
			if (isRadio)
			{
				base.IsRadio = true;
				base.alpha = 191;
			}
		}

		// Token: 0x06002800 RID: 10240 RVA: 0x000F7404 File Offset: 0x000F5604
		public void UpdateColor()
		{
			this.Color = (base.IsEnabled ? Constants.BLACK.GetColor(this.theme) : Constants.DIM_GREY.GetColor(this.theme));
			base.IconColor = (base.IsEnabled ? Constants.WHITE : Constants.GREY);
		}

		// Token: 0x06002801 RID: 10241 RVA: 0x000F745C File Offset: 0x000F565C
		public override void HandleSelectedChanged(bool isSelected)
		{
			base.HandleSelectedChanged(isSelected);
			if (this.currentTween != null)
			{
				this.currentTween.destroy();
				this.currentTween = null;
			}
			if (isSelected)
			{
				this.currentTween = Go.to(this, 0.1f, PhotoSidebarButton.SelectedAnimConfig);
				return;
			}
			this.currentTween = Go.to(this, 0.33f, PhotoSidebarButton.DeselectedAnimConfig);
		}

		// Token: 0x06002802 RID: 10242 RVA: 0x000F74BA File Offset: 0x000F56BA
		protected override void HandleEnabledChanged(bool isEnabled)
		{
			base.HandleEnabledChanged(isEnabled);
			this.UpdateColor();
		}

		// Token: 0x04001B9D RID: 7069
		private GoTween currentTween;

		// Token: 0x04001B9E RID: 7070
		private const int DeselectedAlpha = 191;

		// Token: 0x04001B9F RID: 7071
		private static GoTweenConfig SelectedAnimConfig = new GoTweenConfig().intProp("alpha", 255, false).setEaseType(GoEaseType.QuadIn);

		// Token: 0x04001BA0 RID: 7072
		private static GoTweenConfig DeselectedAnimConfig = new GoTweenConfig().intProp("alpha", 191, false).setEaseType(GoEaseType.QuadOut);
	}
}
