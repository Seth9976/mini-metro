using System;
using System.Collections.Generic;

namespace UI
{
	// Token: 0x020003B9 RID: 953
	public class IconCircleToggleButton : CircleButton
	{
		// Token: 0x06002738 RID: 10040 RVA: 0x000F0A40 File Offset: 0x000EEC40
		public IconCircleToggleButton(Theme theme, Icon.Type type, CircadianColor buttonColor, CircadianColor iconColor, ButtonContext context = null)
			: base(theme, context, 1, -1, false, 1f, true)
		{
			base.AudioProfile = UIAudioProfile.Checkbox;
			this.buttonColor = buttonColor;
			this.iconColor = iconColor;
			this.currentIcon = 0;
			this.AddIcon(type);
			this.Color = this.buttonColor;
		}

		// Token: 0x06002739 RID: 10041 RVA: 0x000F0AA4 File Offset: 0x000EECA4
		public int AddIcon(Icon.Type type)
		{
			Icon icon = new Icon(this.theme, type, this.iconColor, false, -1f, 1);
			icon.Transform = this.circleContainer;
			icon.PartitionId = Main.Instance.Scene.MenuDetailPartitionId;
			if (icon.Size <= 0f)
			{
				icon.Size = 2.2f;
			}
			this.icons.Add(icon);
			int num = this.icons.Count - 1;
			if (num == this.currentIcon)
			{
				this.circleContainer.AddChild(icon);
			}
			return num;
		}

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x0600273A RID: 10042 RVA: 0x000F0B32 File Offset: 0x000EED32
		// (set) Token: 0x0600273B RID: 10043 RVA: 0x000F0B48 File Offset: 0x000EED48
		public int IconAlpha
		{
			get
			{
				return this.icons[0].alpha;
			}
			set
			{
				for (int i = 0; i < this.icons.Count; i++)
				{
					this.icons[i].alpha = value;
				}
			}
		}

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x0600273C RID: 10044 RVA: 0x000F0B7D File Offset: 0x000EED7D
		// (set) Token: 0x0600273D RID: 10045 RVA: 0x000F0B90 File Offset: 0x000EED90
		public float IconSize
		{
			get
			{
				return this.icons[0].Size;
			}
			set
			{
				for (int i = 0; i < this.icons.Count; i++)
				{
					this.icons[i].Size = value;
				}
			}
		}

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x0600273E RID: 10046 RVA: 0x000F065D File Offset: 0x000EE85D
		// (set) Token: 0x0600273F RID: 10047 RVA: 0x000F066A File Offset: 0x000EE86A
		public int CircleAlpha
		{
			get
			{
				return this.circle.alpha;
			}
			set
			{
				this.circle.alpha = value;
			}
		}

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x06002740 RID: 10048 RVA: 0x000F0BC5 File Offset: 0x000EEDC5
		// (set) Token: 0x06002741 RID: 10049 RVA: 0x000F0BD0 File Offset: 0x000EEDD0
		public int CurrentIcon
		{
			get
			{
				return this.currentIcon;
			}
			set
			{
				if (this.currentIcon != value)
				{
					this.icons[this.currentIcon].RemoveFromContainer();
					this.currentIcon = value;
					this.circleContainer.AddChild(this.icons[this.currentIcon]);
				}
			}
		}

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x06002742 RID: 10050 RVA: 0x0000F230 File Offset: 0x0000D430
		public override bool IsHighPriority
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06002743 RID: 10051 RVA: 0x000F0C20 File Offset: 0x000EEE20
		public override void HandleThemeChanged(Theme theme)
		{
			base.HandleThemeChanged(theme);
			this.Color = this.buttonColor;
			for (int i = 0; i < this.icons.Count; i++)
			{
				this.icons[i].HandleThemeChanged(theme);
			}
		}

		// Token: 0x06002744 RID: 10052 RVA: 0x000F069A File Offset: 0x000EE89A
		public override string ToString()
		{
			return string.Format("[IconCircleButton]", Array.Empty<object>());
		}

		// Token: 0x04001AD4 RID: 6868
		private List<Icon> icons = new List<Icon>();

		// Token: 0x04001AD5 RID: 6869
		private int currentIcon;

		// Token: 0x04001AD6 RID: 6870
		private CircadianColor buttonColor;

		// Token: 0x04001AD7 RID: 6871
		private CircadianColor iconColor;
	}
}
