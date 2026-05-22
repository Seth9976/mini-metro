using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001D3 RID: 467
	public class NavigationCancelEvent : NavigationEventBase<NavigationCancelEvent>
	{
		// Token: 0x06000BC7 RID: 3015 RVA: 0x00032157 File Offset: 0x00030357
		static NavigationCancelEvent()
		{
			EventBase<NavigationCancelEvent>.SetCreateFunction(() => new NavigationCancelEvent());
		}
	}
}
