using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001E5 RID: 485
	internal static class PointerEventHelper
	{
		// Token: 0x06000C22 RID: 3106 RVA: 0x000329B0 File Offset: 0x00030BB0
		public static EventBase GetPooled(EventType eventType, Vector3 mousePosition, Vector2 delta, int button, int clickCount, EventModifiers modifiers)
		{
			bool flag = eventType == EventType.MouseDown && !PointerDeviceState.HasAdditionalPressedButtons(PointerId.mousePointerId, button);
			EventBase eventBase;
			if (flag)
			{
				eventBase = PointerEventBase<PointerDownEvent>.GetPooled(eventType, mousePosition, delta, button, clickCount, modifiers);
			}
			else
			{
				bool flag2 = eventType == EventType.MouseUp && !PointerDeviceState.HasAdditionalPressedButtons(PointerId.mousePointerId, button);
				if (flag2)
				{
					eventBase = PointerEventBase<PointerUpEvent>.GetPooled(eventType, mousePosition, delta, button, clickCount, modifiers);
				}
				else
				{
					eventBase = PointerEventBase<PointerMoveEvent>.GetPooled(eventType, mousePosition, delta, button, clickCount, modifiers);
				}
			}
			return eventBase;
		}
	}
}
