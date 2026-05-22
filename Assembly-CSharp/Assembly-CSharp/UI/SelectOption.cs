using System;

namespace UI
{
	// Token: 0x020003DC RID: 988
	public class SelectOption : FContainer
	{
		// Token: 0x060028C1 RID: 10433 RVA: 0x000FA244 File Offset: 0x000F8444
		public SelectOption(Theme theme, StringKey key, object data, int layer)
			: this(new Label(theme, key, SelectOption.labelFont, Constants.BLACK, TextJustification.Center, -1f, Main.Instance.Scene.MenuDetailPartitionId, layer, null), data)
		{
		}

		// Token: 0x060028C2 RID: 10434 RVA: 0x000FA288 File Offset: 0x000F8488
		public SelectOption(Theme theme, LocalizedString text, object data, int layer)
			: this(new Label(theme, text, SelectOption.labelFont, Constants.BLACK, TextJustification.Center, -1f, Main.Instance.Scene.MenuDetailPartitionId, layer, null), data)
		{
		}

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x060028C3 RID: 10435 RVA: 0x000FA2CA File Offset: 0x000F84CA
		// (set) Token: 0x060028C4 RID: 10436 RVA: 0x000FA2D2 File Offset: 0x000F84D2
		public int Index { get; set; }

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x060028C5 RID: 10437 RVA: 0x000FA2DB File Offset: 0x000F84DB
		public object Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x060028C6 RID: 10438 RVA: 0x000FA2E3 File Offset: 0x000F84E3
		// (set) Token: 0x060028C7 RID: 10439 RVA: 0x000FA2EB File Offset: 0x000F84EB
		public bool IsEnabled
		{
			get
			{
				return this.isEnabled;
			}
			set
			{
				if (this.isEnabled == value)
				{
					return;
				}
				this.isEnabled = value;
				this.UpdateColor();
			}
		}

		// Token: 0x060028C8 RID: 10440 RVA: 0x000FA304 File Offset: 0x000F8504
		public void HandleThemeChanged(Theme theme)
		{
			this.isDark = theme.IsDark;
			this.UpdateColor();
		}

		// Token: 0x060028C9 RID: 10441 RVA: 0x000FA318 File Offset: 0x000F8518
		private SelectOption(Label label, object data)
		{
			this.label = label;
			this.label.anchorX = 0.5f;
			this.label.color = Constants.BLACK;
			this.AddChild(this.label);
			this.data = data;
		}

		// Token: 0x060028CA RID: 10442 RVA: 0x000FA374 File Offset: 0x000F8574
		private void UpdateColor()
		{
			CircadianColor circadianColor = (this.isEnabled ? Constants.BLACK : Constants.DIM_GREY);
			this.label.color = (this.isDark ? circadianColor.NightColor : circadianColor.DayColor);
		}

		// Token: 0x04001C01 RID: 7169
		private Label label;

		// Token: 0x04001C02 RID: 7170
		private bool isDark;

		// Token: 0x04001C03 RID: 7171
		private bool isEnabled = true;

		// Token: 0x04001C04 RID: 7172
		private static DeviceVariable<Font> labelFont = new DeviceVariable<Font>(new Font[]
		{
			FontDatabase.Helvetica22Bold,
			FontDatabase.Helvetica30Bold
		});
	}
}
