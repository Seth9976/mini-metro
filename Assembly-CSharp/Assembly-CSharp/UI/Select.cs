using System;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
	// Token: 0x020003DD RID: 989
	public class Select : Element
	{
		// Token: 0x1400003A RID: 58
		// (add) Token: 0x060028CC RID: 10444 RVA: 0x000FA3DC File Offset: 0x000F85DC
		// (remove) Token: 0x060028CD RID: 10445 RVA: 0x000FA414 File Offset: 0x000F8614
		public event Select.SignalDelegate SignalChange;

		// Token: 0x060028CE RID: 10446 RVA: 0x000FA44C File Offset: 0x000F864C
		public Select(Theme theme, bool canLoop, float optionWidth = 230f, int layer = 1, bool useDots = false)
		{
			this.theme = theme;
			this.textHeight = FontDatabase.Helvetica30Bold.GetFFont(LocaleDatabase.Instance.CurrentLocale).lineHeight;
			this.arrowSize = this.textHeight;
			float num = this.textHeight;
			float num2 = optionWidth + this.arrowSize * 2f;
			this.dimensions = new Rect(num2 * -0.5f, num * -0.5f, num2, num);
			this.layer = layer;
			this.canLoop = canLoop;
			this.useDots = useDots;
			this.leftButton = new IconButton(new Icon(theme, Icon.Type.ARROWHEAD, Constants.BLACK, true, this.arrowSize, this.layer), 29f, this.buttonContext);
			this.leftButton.AudioProfile = UIAudioProfile.ArrowLeft;
			this.leftButton.x = this.dimensions.x + this.arrowSize * 0.5f;
			this.leftButton.SignalRelease += this.OnLeft;
			this.AddChild(this.leftButton);
			this.rightButton = new IconButton(new Icon(theme, Icon.Type.ARROWHEAD, Constants.BLACK, false, this.arrowSize, this.layer), 29f, this.buttonContext);
			this.rightButton.AudioProfile = UIAudioProfile.ArrowRight;
			this.rightButton.x = this.dimensions.x + this.dimensions.width - this.arrowSize * 0.5f;
			this.rightButton.SignalRelease += this.OnRight;
			this.AddChild(this.rightButton);
			base.ListenForUpdate(new Futile.FutileUpdateDelegate(this.HandleUpdate));
		}

		// Token: 0x060028CF RID: 10447 RVA: 0x000FA630 File Offset: 0x000F8830
		public virtual void Release()
		{
			this.leftButton.Release();
			this.rightButton.Release();
		}

		// Token: 0x060028D0 RID: 10448 RVA: 0x000FA648 File Offset: 0x000F8848
		public void AddOption(StringKey key, object data, bool isSelected = false)
		{
			this.AddOption(new SelectOption(this.theme, key, data, this.layer), isSelected);
			this.UpdateButtons();
		}

		// Token: 0x060028D1 RID: 10449 RVA: 0x000FA66A File Offset: 0x000F886A
		public void AddOption(LocalizedString text, object data, bool isSelected = false)
		{
			this.AddOption(new SelectOption(this.theme, text, data, this.layer), isSelected);
			this.UpdateButtons();
		}

		// Token: 0x060028D2 RID: 10450 RVA: 0x000FA68C File Offset: 0x000F888C
		public void Clear()
		{
			for (int i = 0; i < this.options.Count; i++)
			{
				this.options[i].RemoveFromContainer();
			}
			this.options.Clear();
			this.SelectionIndex = -1;
		}

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x060028D3 RID: 10451 RVA: 0x000FA6D2 File Offset: 0x000F88D2
		// (set) Token: 0x060028D4 RID: 10452 RVA: 0x000FA6DC File Offset: 0x000F88DC
		public int SelectionIndex
		{
			get
			{
				return this.selectionIndex;
			}
			set
			{
				if (this.selectionIndex == value)
				{
					return;
				}
				SelectOption selection = this.Selection;
				if (selection != null)
				{
					if (this.useDots)
					{
						this.SetDotSelected(this.dots[this.selectionIndex], false);
					}
					else
					{
						selection.isVisible = false;
					}
				}
				this.selectionIndex = value;
				SelectOption selection2 = this.Selection;
				if (selection2 != null)
				{
					if (this.useDots)
					{
						this.SetDotSelected(this.dots[this.selectionIndex], true);
					}
					else
					{
						selection2.isVisible = true;
					}
				}
				if (this.SignalChange != null)
				{
					this.SignalChange(this);
				}
				if (!this.canLoop)
				{
					this.UpdateButtons();
				}
			}
		}

		// Token: 0x060028D5 RID: 10453 RVA: 0x000FA784 File Offset: 0x000F8984
		public bool SelectOptionWithData(object data)
		{
			for (int i = 0; i < this.options.Count; i++)
			{
				if (this.options[i].data.Equals(data))
				{
					this.SelectionIndex = i;
					return true;
				}
			}
			return false;
		}

		// Token: 0x060028D6 RID: 10454 RVA: 0x000FA7CA File Offset: 0x000F89CA
		public void SelectRandomOption()
		{
			this.SelectionIndex = RXRandom.Int(this.options.Count);
		}

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x060028D7 RID: 10455 RVA: 0x000FA7E2 File Offset: 0x000F89E2
		public SelectOption Selection
		{
			get
			{
				if (this.selectionIndex >= 0 && this.selectionIndex < this.options.Count)
				{
					return this.options[this.selectionIndex];
				}
				return null;
			}
		}

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x060028D8 RID: 10456 RVA: 0x000FA813 File Offset: 0x000F8A13
		public Rect Dimensions
		{
			get
			{
				return this.dimensions;
			}
		}

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x060028D9 RID: 10457 RVA: 0x000FA81B File Offset: 0x000F8A1B
		// (set) Token: 0x060028DA RID: 10458 RVA: 0x000FA824 File Offset: 0x000F8A24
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
				this.leftButton.IsEnabled = value;
				this.rightButton.IsEnabled = value;
				for (int i = 0; i < this.options.Count; i++)
				{
					this.options[i].IsEnabled = value;
				}
			}
		}

		// Token: 0x060028DB RID: 10459 RVA: 0x000FA882 File Offset: 0x000F8A82
		public override string ToString()
		{
			return "[UI.Select]";
		}

		// Token: 0x060028DC RID: 10460 RVA: 0x000FA88C File Offset: 0x000F8A8C
		public override void HandleThemeChanged(Theme theme)
		{
			this.theme = theme;
			this.leftButton.HandleThemeChanged(theme);
			this.rightButton.HandleThemeChanged(theme);
			for (int i = 0; i < this.options.Count; i++)
			{
				this.options[i].HandleThemeChanged(theme);
				this.SetDotSelected(this.dots[i], this.selectionIndex == i);
			}
		}

		// Token: 0x060028DD RID: 10461 RVA: 0x000FA8FB File Offset: 0x000F8AFB
		protected override void HandleLockChanged()
		{
			this.leftButton.IsLocked = base.IsLocked;
			this.rightButton.IsLocked = base.IsLocked;
		}

		// Token: 0x060028DE RID: 10462 RVA: 0x000FA920 File Offset: 0x000F8B20
		private void AddOption(SelectOption option, bool isSelected)
		{
			option.Index = this.options.Count;
			option.IsEnabled = this.IsEnabled;
			this.options.Add(option);
			this.AddChild(option);
			option.isVisible = false;
			FInstancedGeoSprite finstancedGeoSprite = new FInstancedGeoSprite(GeoFactory.Instance.UnitCircle, Main.Instance.Scene.MenuDetailPartitionId, this.layer, FInstancedGeoShader.Standard);
			this.SetDotSelected(finstancedGeoSprite, false);
			finstancedGeoSprite.isVisible = this.useDots;
			this.dots.Add(finstancedGeoSprite);
			this.AddChild(finstancedGeoSprite);
			this.UpdateDots();
			if (isSelected)
			{
				if (this.Selection != null)
				{
					if (this.useDots)
					{
						this.SetDotSelected(this.dots[this.selectionIndex], false);
					}
					else
					{
						this.Selection.isVisible = false;
					}
				}
				this.selectionIndex = option.Index;
				if (this.useDots)
				{
					this.SetDotSelected(finstancedGeoSprite, true);
					return;
				}
				option.isVisible = true;
			}
		}

		// Token: 0x060028DF RID: 10463 RVA: 0x000FAA14 File Offset: 0x000F8C14
		private void UpdateButtons()
		{
			this.leftButton.IsEnabled = this.canLoop || this.selectionIndex > 0;
			this.rightButton.IsEnabled = this.canLoop || this.selectionIndex < this.options.Count - 1;
		}

		// Token: 0x060028E0 RID: 10464 RVA: 0x000FAA6C File Offset: 0x000F8C6C
		private void UpdateDots()
		{
			Vector2 vector = new Vector2(-32f * (float)(this.dots.Count - 1) / 2f, 0f);
			for (int i = 0; i < this.dots.Count; i++)
			{
				this.dots[i].SetPosition(vector);
				vector.x += 32f;
			}
			if (this.useDots)
			{
				float num = 32f * (float)(this.dots.Count + 1) + this.arrowSize * 2f;
				this.dimensions.x = num * -0.5f;
				this.dimensions.width = num;
				this.leftButton.x = this.dimensions.x + this.arrowSize * 0.5f;
				this.rightButton.x = this.dimensions.x + this.dimensions.width - this.arrowSize * 0.5f;
			}
		}

		// Token: 0x060028E1 RID: 10465 RVA: 0x000FAB74 File Offset: 0x000F8D74
		private void SetDotSelected(FInstancedGeoSprite dot, bool selected)
		{
			if (selected)
			{
				dot.color = Constants.BLACK.GetColor(this.theme);
				dot.scale = 15f;
				return;
			}
			dot.color = this.theme.UiGreyColor;
			dot.scale = 10f;
		}

		// Token: 0x060028E2 RID: 10466 RVA: 0x000FABC7 File Offset: 0x000F8DC7
		private void HandleUpdate()
		{
			if (!base.IsLocked)
			{
				this.buttonContext.Update();
			}
		}

		// Token: 0x060028E3 RID: 10467 RVA: 0x000FABDC File Offset: 0x000F8DDC
		private void OnLeft(Button button, FTouch position)
		{
			int num = this.selectionIndex - 1;
			if (num < 0)
			{
				num = (this.canLoop ? (this.options.Count - 1) : 0);
			}
			this.SelectionIndex = num;
		}

		// Token: 0x060028E4 RID: 10468 RVA: 0x000FAC18 File Offset: 0x000F8E18
		private void OnRight(Button button, FTouch position)
		{
			int num = this.selectionIndex + 1;
			if (num >= this.options.Count)
			{
				num = (this.canLoop ? 0 : (this.options.Count - 1));
			}
			this.SelectionIndex = num;
		}

		// Token: 0x04001C06 RID: 7174
		private Theme theme;

		// Token: 0x04001C07 RID: 7175
		private ButtonContext buttonContext = new ButtonContext();

		// Token: 0x04001C08 RID: 7176
		private Button leftButton;

		// Token: 0x04001C09 RID: 7177
		private Button rightButton;

		// Token: 0x04001C0A RID: 7178
		private List<SelectOption> options = new List<SelectOption>();

		// Token: 0x04001C0B RID: 7179
		private List<FInstancedGeoSprite> dots = new List<FInstancedGeoSprite>();

		// Token: 0x04001C0C RID: 7180
		private int selectionIndex = -1;

		// Token: 0x04001C0D RID: 7181
		private Rect dimensions;

		// Token: 0x04001C0E RID: 7182
		private int layer;

		// Token: 0x04001C0F RID: 7183
		private float textHeight;

		// Token: 0x04001C10 RID: 7184
		private float arrowSize;

		// Token: 0x04001C11 RID: 7185
		private bool canLoop;

		// Token: 0x04001C12 RID: 7186
		private bool isEnabled = true;

		// Token: 0x04001C13 RID: 7187
		private bool useDots;

		// Token: 0x04001C15 RID: 7189
		private const float ArrowTouchTolerance = 29f;

		// Token: 0x04001C16 RID: 7190
		private const float DotSelectedScale = 15f;

		// Token: 0x04001C17 RID: 7191
		private const float DotUnselectedScale = 10f;

		// Token: 0x04001C18 RID: 7192
		private const float DotSpacing = 32f;

		// Token: 0x020003DE RID: 990
		// (Invoke) Token: 0x060028E6 RID: 10470
		public delegate void SignalDelegate(Select button);
	}
}
