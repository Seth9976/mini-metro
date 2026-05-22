using System;

namespace UI
{
	// Token: 0x020003CE RID: 974
	public class RadioButton : LabelButton
	{
		// Token: 0x0600281F RID: 10271 RVA: 0x000F7D00 File Offset: 0x000F5F00
		public RadioButton(Theme theme, StringKey text, Font font, CircadianColor textColor, CircadianColor buttonColor, CircadianColor selectedButtonColor, float anchorX, float anchorY, ButtonContext context = null)
			: base(theme, text, font, textColor, buttonColor, null, anchorX, anchorY, context, 1, null)
		{
			this.selectedBackgroundColor = selectedButtonColor;
			base.IsRadio = true;
		}

		// Token: 0x06002820 RID: 10272 RVA: 0x000F7D32 File Offset: 0x000F5F32
		public void SetSelectedBackgroundColor(CircadianColor selectedBackgroundColor)
		{
			this.selectedBackgroundColor = selectedBackgroundColor;
			this.UpdateBackgroundColor(false);
		}

		// Token: 0x06002821 RID: 10273 RVA: 0x000F7D42 File Offset: 0x000F5F42
		public override void HandleSelectedChanged(bool isSelected)
		{
			base.HandleSelectedChanged(isSelected);
			this.UpdateBackgroundColor(true);
		}

		// Token: 0x06002822 RID: 10274 RVA: 0x000F7D52 File Offset: 0x000F5F52
		protected override void UpdateBackgroundColor(bool tween = false)
		{
			if (base.IsSelected)
			{
				this.SetBackgroundColor(this.selectedBackgroundColor, tween);
				return;
			}
			base.UpdateBackgroundColor(tween);
		}

		// Token: 0x04001BB5 RID: 7093
		private CircadianColor selectedBackgroundColor;
	}
}
