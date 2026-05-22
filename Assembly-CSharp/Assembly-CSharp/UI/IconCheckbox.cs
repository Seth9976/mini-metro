using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003B5 RID: 949
	public class IconCheckbox : Checkbox
	{
		// Token: 0x06002718 RID: 10008 RVA: 0x000F03C0 File Offset: 0x000EE5C0
		public IconCheckbox(Theme theme, Icon icon, bool initialState, ButtonContext context = null)
			: base(initialState, context)
		{
			this.icon = icon;
			if (this.icon.Size <= 0f)
			{
				this.icon.Size = FontDatabase.Helvetica45Bold.GetFFont(LocaleDatabase.Instance.FallbackLocale).lineHeight;
			}
			this.AddChild(this.icon);
			this.UpdateColor();
			this.UpdateAlpha();
			base.Dimensions = new Rect(icon.Size * -0.5f, icon.Size * -0.5f, icon.Size, icon.Size);
			this.HandleThemeChanged(theme);
		}

		// Token: 0x06002719 RID: 10009 RVA: 0x000F0464 File Offset: 0x000EE664
		public void AddLabel(Label label)
		{
			this.AddChild(label);
			Rect dimensions = base.Dimensions;
			dimensions.width = Mathf.Max(dimensions.width, dimensions.width * 0.5f + label.x + label.textRect.width);
			base.Dimensions = dimensions;
		}

		// Token: 0x0600271A RID: 10010 RVA: 0x000F04BC File Offset: 0x000EE6BC
		protected override void HandleCheckedChanged(bool isChecked)
		{
			this.UpdateAlpha();
		}

		// Token: 0x0600271B RID: 10011 RVA: 0x000F04C4 File Offset: 0x000EE6C4
		public override void HandleThemeChanged(Theme theme)
		{
			this.UpdateColor();
		}

		// Token: 0x0600271C RID: 10012 RVA: 0x00004B87 File Offset: 0x00002D87
		protected override void HandleEnabledChanged(bool isEnabled)
		{
		}

		// Token: 0x0600271D RID: 10013 RVA: 0x000F04CC File Offset: 0x000EE6CC
		private void UpdateColor()
		{
			this.icon.Color = Constants.DARK_GREY;
		}

		// Token: 0x0600271E RID: 10014 RVA: 0x000F04DE File Offset: 0x000EE6DE
		private void UpdateAlpha()
		{
			this.icon.alpha = (base.IsChecked ? 255 : 128);
		}

		// Token: 0x04001AC7 RID: 6855
		private Icon icon;
	}
}
