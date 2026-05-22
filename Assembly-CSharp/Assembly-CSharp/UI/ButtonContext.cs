using System;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
	// Token: 0x0200039A RID: 922
	public class ButtonContext
	{
		// Token: 0x06002600 RID: 9728 RVA: 0x000E861C File Offset: 0x000E681C
		public void Release()
		{
			for (int i = 0; i < this.buttons.Count; i++)
			{
				this.buttons[i].Release();
			}
		}

		// Token: 0x06002601 RID: 9729 RVA: 0x000E8650 File Offset: 0x000E6850
		public void Clear()
		{
			this.buttons.Clear();
			this.overButton = null;
		}

		// Token: 0x06002602 RID: 9730 RVA: 0x000E8664 File Offset: 0x000E6864
		public void AddButton(Button button)
		{
			this.buttons.Add(button);
		}

		// Token: 0x06002603 RID: 9731 RVA: 0x000E8672 File Offset: 0x000E6872
		public void RemoveButton(Button button)
		{
			this.buttons.Remove(button);
		}

		// Token: 0x06002604 RID: 9732 RVA: 0x000E8684 File Offset: 0x000E6884
		public void Update()
		{
			Button button = null;
			for (int i = 0; i < this.buttons.Count; i++)
			{
				if (this.buttons[i].IsHighPriority)
				{
					this.buttons[i].UpdateOverState();
					if (this.buttons[i].IsOver)
					{
						if (this.buttons[i] == this.overButton)
						{
							this.CheckShortcutKeys();
							return;
						}
						button = this.buttons[i];
						break;
					}
				}
			}
			if (button == null && this.overButton != null && !this.overButton.IsHighPriority)
			{
				this.overButton.UpdateOverState();
				if (this.overButton.IsOver)
				{
					button = this.overButton;
				}
			}
			if (button == null)
			{
				for (int j = 0; j < this.buttons.Count; j++)
				{
					if (this.buttons[j] != this.overButton && !this.buttons[j].IsHighPriority)
					{
						this.buttons[j].UpdateOverState();
						if (this.buttons[j].IsOver)
						{
							button = this.buttons[j];
							break;
						}
					}
				}
			}
			if (button != this.overButton)
			{
				if (this.overButton != null)
				{
					this.overButton.HandleOverChanged(false);
				}
				for (int k = 0; k < this.buttons.Count; k++)
				{
					if (this.buttons[k] != button)
					{
						this.buttons[k].HandleOverButtonChanged(button);
					}
				}
				this.overButton = button;
				if (this.overButton != null)
				{
					this.overButton.HandleOverChanged(true);
				}
			}
			this.CheckShortcutKeys();
		}

		// Token: 0x06002605 RID: 9733 RVA: 0x000E882C File Offset: 0x000E6A2C
		public void Reset(bool tween)
		{
			if (this.overButton != null)
			{
				this.overButton.IsOver = false;
				this.overButton.HandleOverChanged(false);
			}
			this.overButton = null;
			for (int i = 0; i < this.buttons.Count; i++)
			{
				this.buttons[i].HandleOverButtonChanged(null);
			}
			if (!tween)
			{
				for (int j = 0; j < this.buttons.Count; j++)
				{
					this.buttons[j].CancelAnimation();
				}
			}
		}

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06002606 RID: 9734 RVA: 0x000E88B2 File Offset: 0x000E6AB2
		public Button OverButton
		{
			get
			{
				return this.overButton;
			}
		}

		// Token: 0x06002607 RID: 9735 RVA: 0x000E88BC File Offset: 0x000E6ABC
		private void CheckShortcutKeys()
		{
			for (int i = 0; i < this.buttons.Count; i++)
			{
				Button button = this.buttons[i];
				if (button.ShortcutKey != KeyCode.None && (Input.GetKeyDown(button.ShortcutKey) || Input.GetKeyDown(button.AlternateShortcutKey)))
				{
					bool flag = false;
					for (int j = 0; j < ButtonContext.handledKeys.Count; j++)
					{
						if (ButtonContext.handledKeys[j] == button.ShortcutKey)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						ButtonContext.handledKeys.Add(button.ShortcutKey);
						button.HandleShortcutKeyDown();
					}
				}
			}
		}

		// Token: 0x06002608 RID: 9736 RVA: 0x000E8958 File Offset: 0x000E6B58
		public static void ClearHandledKeys()
		{
			ButtonContext.handledKeys.Clear();
		}

		// Token: 0x06002609 RID: 9737 RVA: 0x000E8964 File Offset: 0x000E6B64
		public void CancelTouches()
		{
			for (int i = 0; i < this.buttons.Count; i++)
			{
				this.buttons[i].CancelTouch();
			}
		}

		// Token: 0x0600260A RID: 9738 RVA: 0x000E8998 File Offset: 0x000E6B98
		public void OnRadioSelect(Button newSelectedButton)
		{
			for (int i = 0; i < this.buttons.Count; i++)
			{
				if (this.buttons[i].IsRadio)
				{
					if (this.buttons[i] != newSelectedButton)
					{
						this.buttons[i].IsSelected = false;
					}
					this.buttons[i].HandleSelectedButtonChanged(newSelectedButton);
				}
			}
		}

		// Token: 0x0600260B RID: 9739 RVA: 0x000E8A04 File Offset: 0x000E6C04
		public bool AnyRadioButtonSelected()
		{
			for (int i = 0; i < this.buttons.Count; i++)
			{
				if (this.buttons[i].IsRadio && this.buttons[i].IsSelected)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04001992 RID: 6546
		private List<Button> buttons = new List<Button>();

		// Token: 0x04001993 RID: 6547
		private Button overButton;

		// Token: 0x04001994 RID: 6548
		private static List<KeyCode> handledKeys = new List<KeyCode>();
	}
}
