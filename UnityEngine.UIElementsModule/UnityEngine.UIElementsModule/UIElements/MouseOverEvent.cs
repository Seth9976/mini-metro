using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001C4 RID: 452
	[EventCategory(EventCategory.EnterLeave)]
	public class MouseOverEvent : MouseEventBase<MouseOverEvent>
	{
		// Token: 0x06000B8D RID: 2957 RVA: 0x00031585 File Offset: 0x0002F785
		static MouseOverEvent()
		{
			EventBase<MouseOverEvent>.SetCreateFunction(() => new MouseOverEvent());
		}
	}
}
