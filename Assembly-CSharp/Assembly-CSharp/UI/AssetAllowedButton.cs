using System;

namespace UI
{
	// Token: 0x0200038F RID: 911
	public class AssetAllowedButton : CircleButton
	{
		// Token: 0x0600256D RID: 9581 RVA: 0x000E5E10 File Offset: 0x000E4010
		public AssetAllowedButton(Theme theme, AssetType type, CircadianColor color, CircadianColor secondaryColor, float radius = 2.2f, float size = -1f, ButtonContext context = null, bool useSmallCircle = true)
			: base(theme, context, 1, -1, false, 1f, useSmallCircle)
		{
			this.icon = new Icon(theme, type, color, secondaryColor, size, 1);
			this.icon.Transform = this.circleContainer;
			this.icon.PartitionId = Main.Instance.Scene.MenuDetailPartitionId;
			base.ActiveRadius = radius;
			base.InactiveRadius = 0f;
			base.OverRadius = base.ActiveRadius;
			base.SelectedRadius = base.ActiveRadius;
			this.secondaryColor = secondaryColor;
			base.SetColor(theme.IsDark ? this.secondaryColor.NightColor : this.secondaryColor.DayColor, false);
			if (this.icon.Size <= 0f)
			{
				this.icon.Size = 2.2f;
			}
			this.circleContainer.AddChild(this.icon);
		}

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x0600256E RID: 9582 RVA: 0x0000F230 File Offset: 0x0000D430
		public override bool IsHighPriority
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600256F RID: 9583 RVA: 0x000E5EFB File Offset: 0x000E40FB
		public override void HandleThemeChanged(Theme theme)
		{
			base.HandleThemeChanged(theme);
			this.icon.HandleThemeChanged(theme);
			base.SetColor(theme.IsDark ? this.secondaryColor.NightColor : this.secondaryColor.DayColor, false);
		}

		// Token: 0x06002570 RID: 9584 RVA: 0x000E5F37 File Offset: 0x000E4137
		public override string ToString()
		{
			return string.Format("[AssetAllowedButton]", Array.Empty<object>());
		}

		// Token: 0x0400193F RID: 6463
		private Icon icon;

		// Token: 0x04001940 RID: 6464
		private CircadianColor secondaryColor;
	}
}
