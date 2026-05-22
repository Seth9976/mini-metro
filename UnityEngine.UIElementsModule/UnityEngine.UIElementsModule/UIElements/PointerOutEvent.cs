using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001F9 RID: 505
	[EventCategory(EventCategory.EnterLeave)]
	public sealed class PointerOutEvent : PointerEventBase<PointerOutEvent>
	{
		// Token: 0x06000CAA RID: 3242 RVA: 0x00034402 File Offset: 0x00032602
		static PointerOutEvent()
		{
			EventBase<PointerOutEvent>.SetCreateFunction(() => new PointerOutEvent());
		}
	}
}
