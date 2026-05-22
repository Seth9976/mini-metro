using System;

namespace UI
{
	// Token: 0x020003A5 RID: 933
	public class ConfirmWidget : Element
	{
		// Token: 0x1400002F RID: 47
		// (add) Token: 0x06002694 RID: 9876 RVA: 0x000EC4B4 File Offset: 0x000EA6B4
		// (remove) Token: 0x06002695 RID: 9877 RVA: 0x000EC4EC File Offset: 0x000EA6EC
		public event ConfirmWidget.ConfirmEventDelegate SignalConfirm;

		// Token: 0x06002696 RID: 9878 RVA: 0x000EC524 File Offset: 0x000EA724
		public ConfirmWidget(Button button, Button confirmButton, Button cancelButton)
		{
			this.button = button;
			this.button.SignalRelease += this.OnButton;
			this.AddChild(this.button);
			this.confirmButton = confirmButton;
			this.confirmButton.SignalRelease += this.OnConfirm;
			this.AddChild(this.confirmButton);
			this.confirmButton.isVisible = false;
			this.cancelButton = cancelButton;
			this.cancelButton.SignalRelease += this.OnCancel;
			this.AddChild(this.cancelButton);
			this.cancelButton.isVisible = false;
		}

		// Token: 0x06002697 RID: 9879 RVA: 0x000EC5CD File Offset: 0x000EA7CD
		private void OnButton(Button button, FTouch touch)
		{
			this.button.isVisible = false;
			this.confirmButton.isVisible = true;
			this.cancelButton.isVisible = true;
		}

		// Token: 0x06002698 RID: 9880 RVA: 0x000EC5F3 File Offset: 0x000EA7F3
		private void OnConfirm(Button button, FTouch touch)
		{
			if (this.SignalConfirm != null)
			{
				this.SignalConfirm();
			}
			this.button.isVisible = true;
			this.confirmButton.isVisible = false;
			this.cancelButton.isVisible = false;
		}

		// Token: 0x06002699 RID: 9881 RVA: 0x000EC62C File Offset: 0x000EA82C
		private void OnCancel(Button button, FTouch touch)
		{
			this.button.isVisible = true;
			this.confirmButton.isVisible = false;
			this.cancelButton.isVisible = false;
		}

		// Token: 0x04001A00 RID: 6656
		private Button button;

		// Token: 0x04001A01 RID: 6657
		private Button confirmButton;

		// Token: 0x04001A02 RID: 6658
		private Button cancelButton;

		// Token: 0x020003A6 RID: 934
		// (Invoke) Token: 0x0600269B RID: 9883
		public delegate void ConfirmEventDelegate();
	}
}
