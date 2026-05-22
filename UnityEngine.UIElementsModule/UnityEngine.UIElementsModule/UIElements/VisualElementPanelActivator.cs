using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200038B RID: 907
	internal class VisualElementPanelActivator
	{
		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x0600185C RID: 6236 RVA: 0x00067070 File Offset: 0x00065270
		// (set) Token: 0x0600185D RID: 6237 RVA: 0x00067078 File Offset: 0x00065278
		public bool isActive { get; private set; }

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x0600185E RID: 6238 RVA: 0x00067081 File Offset: 0x00065281
		// (set) Token: 0x0600185F RID: 6239 RVA: 0x00067089 File Offset: 0x00065289
		public bool isDetaching { get; private set; }

		// Token: 0x06001860 RID: 6240 RVA: 0x00067092 File Offset: 0x00065292
		public VisualElementPanelActivator(IVisualElementPanelActivatable activatable)
		{
			this.m_Activatable = activatable;
			this.m_OnAttachToPanelCallback = new EventCallback<AttachToPanelEvent>(this.OnEnter);
			this.m_OnDetachFromPanelCallback = new EventCallback<DetachFromPanelEvent>(this.OnLeave);
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x000670C8 File Offset: 0x000652C8
		public void SetActive(bool action)
		{
			bool flag = this.isActive != action;
			if (flag)
			{
				this.isActive = action;
				bool isActive = this.isActive;
				if (isActive)
				{
					this.m_Activatable.element.RegisterCallback<AttachToPanelEvent>(this.m_OnAttachToPanelCallback, TrickleDown.NoTrickleDown);
					this.m_Activatable.element.RegisterCallback<DetachFromPanelEvent>(this.m_OnDetachFromPanelCallback, TrickleDown.NoTrickleDown);
					this.SendActivation();
				}
				else
				{
					this.m_Activatable.element.UnregisterCallback<AttachToPanelEvent>(this.m_OnAttachToPanelCallback, TrickleDown.NoTrickleDown);
					this.m_Activatable.element.UnregisterCallback<DetachFromPanelEvent>(this.m_OnDetachFromPanelCallback, TrickleDown.NoTrickleDown);
					this.SendDeactivation();
				}
			}
		}

		// Token: 0x06001862 RID: 6242 RVA: 0x00067174 File Offset: 0x00065374
		public void SendActivation()
		{
			bool flag = this.m_Activatable.CanBeActivated();
			if (flag)
			{
				this.m_Activatable.OnPanelActivate();
			}
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x000671A0 File Offset: 0x000653A0
		public void SendDeactivation()
		{
			bool flag = this.m_Activatable.CanBeActivated();
			if (flag)
			{
				this.m_Activatable.OnPanelDeactivate();
			}
		}

		// Token: 0x06001864 RID: 6244 RVA: 0x000671CC File Offset: 0x000653CC
		private void OnEnter(AttachToPanelEvent evt)
		{
			bool isActive = this.isActive;
			if (isActive)
			{
				this.SendActivation();
			}
		}

		// Token: 0x06001865 RID: 6245 RVA: 0x000671F0 File Offset: 0x000653F0
		private void OnLeave(DetachFromPanelEvent evt)
		{
			bool isActive = this.isActive;
			if (isActive)
			{
				this.isDetaching = true;
				try
				{
					this.SendDeactivation();
				}
				finally
				{
					this.isDetaching = false;
				}
			}
		}

		// Token: 0x04000C40 RID: 3136
		private IVisualElementPanelActivatable m_Activatable;

		// Token: 0x04000C43 RID: 3139
		private EventCallback<AttachToPanelEvent> m_OnAttachToPanelCallback;

		// Token: 0x04000C44 RID: 3140
		private EventCallback<DetachFromPanelEvent> m_OnDetachFromPanelCallback;
	}
}
