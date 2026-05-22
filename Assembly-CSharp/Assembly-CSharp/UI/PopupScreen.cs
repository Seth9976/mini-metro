using System;

namespace UI
{
	// Token: 0x020003CC RID: 972
	public class PopupScreen : MenuScreen
	{
		// Token: 0x06002813 RID: 10259 RVA: 0x000F77FB File Offset: 0x000F59FB
		public PopupScreen(Menu menu)
			: base(menu)
		{
			this.IsVisible = false;
		}

		// Token: 0x06002814 RID: 10260 RVA: 0x000F7816 File Offset: 0x000F5A16
		public void Show()
		{
			base.Menu.ModalScreen = this;
		}

		// Token: 0x06002815 RID: 10261 RVA: 0x000F7824 File Offset: 0x000F5A24
		public void Hide()
		{
			base.Menu.ModalScreen = null;
		}

		// Token: 0x06002816 RID: 10262 RVA: 0x000F7834 File Offset: 0x000F5A34
		public override void HandleTransitionIn(Screen previousScreen)
		{
			base.HandleTransitionIn(previousScreen);
			this.isHiding = false;
			this.IsVisible = true;
			base.Frame.IsLocked = true;
			base.GlobalFrame.IsLocked = true;
			base.Position = previousScreen.Position;
			base.Rotation = previousScreen.Rotation;
			float num = 0.2f;
			Main.Instance.PostFx.ConfigureBlur(1f, PostFx.MaskState.DISABLE, 3f, num, 0f);
			this.transitionTimer = num;
			base.Frame.alpha = 0;
			Go.to(base.Frame, num, new GoTweenConfig().intProp("alpha", 255, false));
		}

		// Token: 0x06002817 RID: 10263 RVA: 0x000F78E4 File Offset: 0x000F5AE4
		public override void HandleTransitionOut(Screen nextScreen)
		{
			base.HandleTransitionOut(nextScreen);
			this.isHiding = true;
			float num = 0.2f;
			Main.Instance.PostFx.ConfigureBlur(0f, PostFx.MaskState.RETAIN, 1f, num, 0f);
			this.transitionTimer = num;
			base.Frame.alpha = 255;
			Go.to(base.Frame, num, new GoTweenConfig().intProp("alpha", 0, false));
			base.Frame.IsLocked = true;
			base.GlobalFrame.IsLocked = true;
		}

		// Token: 0x06002818 RID: 10264 RVA: 0x000F7974 File Offset: 0x000F5B74
		public override void Update(TimeInterval time)
		{
			if (this.transitionTimer > 0f)
			{
				this.transitionTimer -= time.UnsyncedDelta;
				if (this.transitionTimer <= 0f)
				{
					this.transitionTimer = -1f;
					if (this.isHiding)
					{
						base.Menu.ModalScreen = null;
						this.IsVisible = false;
						return;
					}
					base.Frame.IsLocked = false;
					base.GlobalFrame.IsLocked = false;
				}
			}
		}

		// Token: 0x04001BA7 RID: 7079
		private float transitionTimer = -1f;

		// Token: 0x04001BA8 RID: 7080
		private bool isHiding;

		// Token: 0x04001BA9 RID: 7081
		protected static DeviceVariable<float> MessageWidth = new DeviceVariable<float>(new float[] { 625f, 625f });

		// Token: 0x04001BAA RID: 7082
		protected static DeviceVariable<Font> MessageFont = new DeviceVariable<Font>(new Font[]
		{
			FontDatabase.Helvetica28,
			FontDatabase.Helvetica28
		});

		// Token: 0x04001BAB RID: 7083
		protected static DeviceVariable<float> ButtonSize = new DeviceVariable<float>(new float[] { 35f, 70f });

		// Token: 0x04001BAC RID: 7084
		protected static DeviceVariable<float> ButtonMargin = new DeviceVariable<float>(new float[] { 72f, 112f });
	}
}
