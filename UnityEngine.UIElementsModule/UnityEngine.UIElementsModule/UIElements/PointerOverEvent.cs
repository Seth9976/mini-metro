using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001F7 RID: 503
	[EventCategory(EventCategory.EnterLeave)]
	public sealed class PointerOverEvent : PointerEventBase<PointerOverEvent>
	{
		// Token: 0x06000CA5 RID: 3237 RVA: 0x000343CD File Offset: 0x000325CD
		static PointerOverEvent()
		{
			EventBase<PointerOverEvent>.SetCreateFunction(() => new PointerOverEvent());
		}
	}
}
