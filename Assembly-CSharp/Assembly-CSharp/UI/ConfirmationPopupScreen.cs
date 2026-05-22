using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003A3 RID: 931
	public class ConfirmationPopupScreen : PopupScreen
	{
		// Token: 0x0600268E RID: 9870 RVA: 0x000EC214 File Offset: 0x000EA414
		public ConfirmationPopupScreen(Menu menu, float scale, StringId stringId, Action confirmEvent = null, Action cancelEvent = null)
			: base(menu)
		{
			this.panel = new Panel(base.Theme, PopupScreen.MessageWidth, false, null);
			this.confirmLabel = this.panel.AddParagraph(stringId, PopupScreen.MessageFont, TextJustification.Center, 4f, 4f, 1);
			this.confirmLabel.anchorX = 0.5f;
			this.confirmLabel.x = PopupScreen.MessageWidth * 0.5f;
			this.confirmLabel.y = 0f;
			if (confirmEvent != null)
			{
				Button.TouchEventDelegate touchEventDelegate = delegate(Button button, FTouch touch)
				{
					confirmEvent();
				};
				this.confirmButton = this.panel.AddTickButton(PopupScreen.ButtonSize, 1, touchEventDelegate);
				this.confirmButton.SetPosition(new Vector2(this.panel.Width * 0.5f - PopupScreen.ButtonSize * 1.57f, 0f));
			}
			if (cancelEvent != null)
			{
				Button.TouchEventDelegate touchEventDelegate2 = delegate(Button button, FTouch touch)
				{
					cancelEvent();
				};
				this.cancelButton = this.panel.AddCrossButton(PopupScreen.ButtonSize, 1, touchEventDelegate2);
				this.cancelButton.SetPosition(new Vector2(this.panel.Width * 0.5f + PopupScreen.ButtonSize * 1.57f, 0f));
			}
			this.panel.Build(0.5f, 0f);
			base.Frame.AddPanel(this.panel);
			base.Scale = scale;
		}

		// Token: 0x0600268F RID: 9871 RVA: 0x000EC3C4 File Offset: 0x000EA5C4
		public void ResetPanelPosition()
		{
			base.Frame.Reset(false);
			float num = -(this.confirmLabel.textRect.height + PopupScreen.ButtonMargin);
			if (this.confirmButton != null)
			{
				this.confirmButton.SetPosition(this.confirmButton.GetPosition().x, num);
			}
			if (this.cancelButton != null)
			{
				this.cancelButton.SetPosition(this.cancelButton.GetPosition().x, num);
			}
			float num2 = this.confirmLabel.textRect.height + PopupScreen.ButtonMargin + PopupScreen.ButtonSize;
			this.panel.SetPosition(new Vector2(0f, num2 * 0.5f));
		}

		// Token: 0x06002690 RID: 9872 RVA: 0x000EC48B File Offset: 0x000EA68B
		public override void HandleTransitionIn(Screen previousScreen)
		{
			base.HandleTransitionIn(previousScreen);
			this.ResetPanelPosition();
		}

		// Token: 0x040019FA RID: 6650
		private Panel panel;

		// Token: 0x040019FB RID: 6651
		private Label confirmLabel;

		// Token: 0x040019FC RID: 6652
		private Button confirmButton;

		// Token: 0x040019FD RID: 6653
		private Button cancelButton;
	}
}
