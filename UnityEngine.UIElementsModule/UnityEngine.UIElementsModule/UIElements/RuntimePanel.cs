using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200021E RID: 542
	internal class RuntimePanel : BaseRuntimePanel
	{
		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x00036D28 File Offset: 0x00034F28
		public PanelSettings panelSettings
		{
			get
			{
				return this.m_PanelSettings;
			}
		}

		// Token: 0x06000D99 RID: 3481 RVA: 0x00036D30 File Offset: 0x00034F30
		public static RuntimePanel Create(ScriptableObject ownerObject)
		{
			return new RuntimePanel(ownerObject);
		}

		// Token: 0x06000D9A RID: 3482 RVA: 0x00036D48 File Offset: 0x00034F48
		private RuntimePanel(ScriptableObject ownerObject)
			: base(ownerObject, RuntimePanel.s_EventDispatcher)
		{
			this.focusController = new FocusController(new NavigateFocusRing(this.visualTree));
			this.m_PanelSettings = ownerObject as PanelSettings;
			base.name = ((this.m_PanelSettings != null) ? this.m_PanelSettings.name : "RuntimePanel");
			this.visualTree.RegisterCallback<FocusEvent, RuntimePanel>(delegate(FocusEvent e, RuntimePanel p)
			{
				p.OnElementFocus(e);
			}, this, TrickleDown.TrickleDown);
		}

		// Token: 0x06000D9B RID: 3483 RVA: 0x00036DDC File Offset: 0x00034FDC
		public override void Update()
		{
			bool flag = this.m_PanelSettings != null;
			if (flag)
			{
				this.m_PanelSettings.ApplyPanelSettings();
			}
			base.Update();
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x00036E0D File Offset: 0x0003500D
		private void OnElementFocus(FocusEvent evt)
		{
			UIElementsRuntimeUtility.defaultEventSystem.OnFocusEvent(this, evt);
		}

		// Token: 0x040006BB RID: 1723
		internal static readonly EventDispatcher s_EventDispatcher = RuntimeEventDispatcher.Create();

		// Token: 0x040006BC RID: 1724
		private readonly PanelSettings m_PanelSettings;
	}
}
