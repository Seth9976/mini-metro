using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001C6 RID: 454
	[EventCategory(EventCategory.EnterLeave)]
	public class MouseOutEvent : MouseEventBase<MouseOutEvent>
	{
		// Token: 0x06000B92 RID: 2962 RVA: 0x000315BA File Offset: 0x0002F7BA
		static MouseOutEvent()
		{
			EventBase<MouseOutEvent>.SetCreateFunction(() => new MouseOutEvent());
		}
	}
}
