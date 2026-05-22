using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200038A RID: 906
	internal interface IVisualElementPanelActivatable
	{
		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06001858 RID: 6232
		VisualElement element { get; }

		// Token: 0x06001859 RID: 6233
		bool CanBeActivated();

		// Token: 0x0600185A RID: 6234
		void OnPanelActivate();

		// Token: 0x0600185B RID: 6235
		void OnPanelDeactivate();
	}
}
