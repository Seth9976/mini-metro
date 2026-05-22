using System;
using JetBrains.Annotations;

namespace UI
{
	// Token: 0x020003CA RID: 970
	public class PlatformConnectionWidget : Element
	{
		// Token: 0x14000030 RID: 48
		// (add) Token: 0x06002804 RID: 10244 RVA: 0x000F751C File Offset: 0x000F571C
		// (remove) Token: 0x06002805 RID: 10245 RVA: 0x000F7554 File Offset: 0x000F5754
		public event PlatformConnectionWidget.ConnectionRequestDelegate SignalConnectRequest;

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x06002806 RID: 10246 RVA: 0x000F758C File Offset: 0x000F578C
		// (remove) Token: 0x06002807 RID: 10247 RVA: 0x000F75C4 File Offset: 0x000F57C4
		public event PlatformConnectionWidget.ConnectionRequestDelegate SignalDisconnectRequest;

		// Token: 0x06002808 RID: 10248 RVA: 0x000F75FC File Offset: 0x000F57FC
		public PlatformConnectionWidget([NotNull] Button connectButton, [CanBeNull] Button disconnectButton, [CanBeNull] OutlineIconCheckbox connectedCheckmark)
		{
			this.connectButton = connectButton;
			this.connectButton.SignalRelease += this.OnConnect;
			this.AddChild(this.connectButton);
			if (disconnectButton != null)
			{
				this.disconnectButton = disconnectButton;
				this.disconnectButton.SignalRelease += this.OnDisconnect;
				this.AddChild(this.disconnectButton);
			}
			if (connectedCheckmark != null)
			{
				this.connectedCheckmark = connectedCheckmark;
				this.connectedCheckmark.IsChecked = true;
				this.connectedCheckmark.IsEnabled = false;
				this.AddChild(this.connectedCheckmark);
			}
			this.AddChild(this.connectingIndicator);
			Platform.Instance.SignalConnectionChange += this.HandlePlatformConnectionChange;
			this.OnPlatformState(Platform.Instance.LeaderboardState);
		}

		// Token: 0x06002809 RID: 10249 RVA: 0x000F76D1 File Offset: 0x000F58D1
		protected override void HandleLockChanged()
		{
			base.HandleLockChanged();
			this.connectButton.IsLocked = base.IsLocked;
			if (this.disconnectButton != null)
			{
				this.disconnectButton.IsLocked = base.IsLocked;
			}
		}

		// Token: 0x0600280A RID: 10250 RVA: 0x000F7703 File Offset: 0x000F5903
		private void OnConnect(Button button, FTouch touch)
		{
			if (this.SignalConnectRequest != null)
			{
				this.SignalConnectRequest(this);
			}
		}

		// Token: 0x0600280B RID: 10251 RVA: 0x000F7719 File Offset: 0x000F5919
		private void OnDisconnect(Button button, FTouch touch)
		{
			if (this.SignalDisconnectRequest != null)
			{
				this.SignalDisconnectRequest(this);
			}
		}

		// Token: 0x0600280C RID: 10252 RVA: 0x000F7730 File Offset: 0x000F5930
		private void ConfigureButton(bool isConnectVisible, bool isDisconnectVisible, bool isEnabled)
		{
			this.connectButton.isVisible = isConnectVisible;
			this.connectButton.IsEnabled = isEnabled;
			if (this.disconnectButton != null)
			{
				this.disconnectButton.isVisible = isDisconnectVisible;
				this.disconnectButton.IsEnabled = isEnabled;
			}
			if (this.connectedCheckmark != null)
			{
				this.connectedCheckmark.isVisible = isDisconnectVisible;
			}
			if (!isConnectVisible || isEnabled)
			{
				this.connectingIndicator.RemoveAllChildren();
			}
		}

		// Token: 0x0600280D RID: 10253 RVA: 0x000F779A File Offset: 0x000F599A
		private void HandlePlatformConnectionChange(Platform platform)
		{
			this.OnPlatformState(platform.LeaderboardState);
		}

		// Token: 0x0600280E RID: 10254 RVA: 0x000F77A8 File Offset: 0x000F59A8
		private void OnPlatformState(PlatformLeaderboardState leaderboardState)
		{
			switch (leaderboardState)
			{
			case PlatformLeaderboardState.NotSupported:
			case PlatformLeaderboardState.CannotLogIn:
			case PlatformLeaderboardState.NotAvailable:
				this.ConfigureButton(false, false, false);
				return;
			case PlatformLeaderboardState.NotLoggedIn:
				this.ConfigureButton(true, false, true);
				return;
			case PlatformLeaderboardState.WaitingOnInitialization:
				this.ConfigureButton(true, false, false);
				return;
			case PlatformLeaderboardState.Available:
				this.ConfigureButton(false, true, true);
				return;
			default:
				return;
			}
		}

		// Token: 0x04001BA1 RID: 7073
		private readonly Button connectButton;

		// Token: 0x04001BA2 RID: 7074
		private readonly Button disconnectButton;

		// Token: 0x04001BA3 RID: 7075
		private readonly OutlineIconCheckbox connectedCheckmark;

		// Token: 0x04001BA4 RID: 7076
		private readonly FContainer connectingIndicator = new FContainer();

		// Token: 0x020003CB RID: 971
		// (Invoke) Token: 0x06002810 RID: 10256
		public delegate void ConnectionRequestDelegate(PlatformConnectionWidget widget);
	}
}
