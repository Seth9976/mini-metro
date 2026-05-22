using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001D5 RID: 469
	public class NavigationSubmitEvent : NavigationEventBase<NavigationSubmitEvent>
	{
		// Token: 0x06000BCC RID: 3020 RVA: 0x0003218C File Offset: 0x0003038C
		static NavigationSubmitEvent()
		{
			EventBase<NavigationSubmitEvent>.SetCreateFunction(() => new NavigationSubmitEvent());
		}
	}
}
