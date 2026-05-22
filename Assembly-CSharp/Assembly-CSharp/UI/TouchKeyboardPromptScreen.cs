using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003E7 RID: 999
	public class TouchKeyboardPromptScreen : PopupScreen
	{
		// Token: 0x0600291C RID: 10524 RVA: 0x000FB914 File Offset: 0x000F9B14
		public TouchKeyboardPromptScreen(Menu menu, float scale, StringId stringId, TouchKeyboardPromptScreen.OnKeyboardDone onDone)
			: base(menu)
		{
			this.panel = new Panel(base.Theme, PopupScreen.MessageWidth, false, null);
			this.onDoneHandler = onDone;
			this.confirmLabel = this.panel.AddParagraph(stringId, PopupScreen.MessageFont, TextJustification.Center, 4f, 4f, 1);
			this.confirmLabel.anchorX = 0.5f;
			this.confirmLabel.x = PopupScreen.MessageWidth * 0.5f;
			this.confirmLabel.y = 0f;
			this.panel.Build(0.5f, 0f);
			base.Frame.AddPanel(this.panel);
			this.panel.alpha = 0;
			base.Scale = scale;
		}

		// Token: 0x0600291D RID: 10525 RVA: 0x000FB9FC File Offset: 0x000F9BFC
		public override void Update(TimeInterval time)
		{
			if (this.keyboard != null)
			{
				if (this.IsTouchScreenKeyboardVisible && !this.awaitingKeyboardInput)
				{
					this.awaitingKeyboardInput = true;
					this.ShowPrompt();
					if (!this.hasCalculatedPanelPositon)
					{
						this.ResetPanelPosition();
						this.hasCalculatedPanelPositon = true;
					}
				}
				else if ((this.keyboard.status == TouchScreenKeyboard.Status.Canceled && this.awaitingKeyboardInput) || Input.GetKeyDown(KeyCode.Escape))
				{
					base.Hide();
					this.HideKeyboard();
					this.awaitingKeyboardInput = false;
				}
				else if (this.keyboard.status == TouchScreenKeyboard.Status.Done && this.awaitingKeyboardInput)
				{
					this.previousEmailAddress = this.keyboard.text;
					this.onDoneHandler(this.previousEmailAddress);
					base.Hide();
					this.HideKeyboard();
					this.awaitingKeyboardInput = false;
				}
			}
			base.Update(time);
		}

		// Token: 0x0600291E RID: 10526 RVA: 0x000FBAD4 File Offset: 0x000F9CD4
		public void ResetPanelPosition()
		{
			base.Frame.Reset(false);
			float num = this.KeyboardHeight / Futile.screen.pixelHeight * Futile.screen.height;
			float num2 = num + (Futile.screen.height - num) * 0.5f;
			num2 -= Futile.screen.halfHeight;
			this.panel.SetPosition(new Vector2(0f, num2));
		}

		// Token: 0x0600291F RID: 10527 RVA: 0x000FBB42 File Offset: 0x000F9D42
		public override void HandleTransitionIn(Screen previousScreen)
		{
			base.HandleTransitionIn(previousScreen);
			this.keyboard = TouchScreenKeyboard.Open(this.previousEmailAddress, TouchScreenKeyboardType.EmailAddress);
		}

		// Token: 0x06002920 RID: 10528 RVA: 0x000FBB5D File Offset: 0x000F9D5D
		public override void HandleTransitionOut(Screen previousScreen)
		{
			Go.to(this.panel, 0.2f, new GoTweenConfig().intProp("alpha", 0, false));
			base.HandleTransitionOut(previousScreen);
		}

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x06002921 RID: 10529 RVA: 0x000F24A9 File Offset: 0x000F06A9
		private float KeyboardHeight
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x06002922 RID: 10530 RVA: 0x000FBB88 File Offset: 0x000F9D88
		private void HideKeyboard()
		{
			if (this.keyboard != null && this.keyboard.active)
			{
				this.keyboard.active = false;
			}
		}

		// Token: 0x06002923 RID: 10531 RVA: 0x000FBBAB File Offset: 0x000F9DAB
		private void ShowPrompt()
		{
			Go.to(this.panel, 0.2f, new GoTweenConfig().intProp("alpha", 255, false));
		}

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06002924 RID: 10532 RVA: 0x00003D18 File Offset: 0x00001F18
		private bool IsTouchScreenKeyboardVisible
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001C39 RID: 7225
		private Panel panel;

		// Token: 0x04001C3A RID: 7226
		private Label confirmLabel;

		// Token: 0x04001C3B RID: 7227
		private TouchKeyboardPromptScreen.OnKeyboardDone onDoneHandler;

		// Token: 0x04001C3C RID: 7228
		private bool awaitingKeyboardInput;

		// Token: 0x04001C3D RID: 7229
		private bool hasCalculatedPanelPositon;

		// Token: 0x04001C3E RID: 7230
		private TouchScreenKeyboard keyboard;

		// Token: 0x04001C3F RID: 7231
		private string previousEmailAddress = "";

		// Token: 0x020003E8 RID: 1000
		// (Invoke) Token: 0x06002926 RID: 10534
		public delegate void OnKeyboardDone(string content);
	}
}
