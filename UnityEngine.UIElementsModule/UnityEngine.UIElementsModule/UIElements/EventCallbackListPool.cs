using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x0200018A RID: 394
	internal class EventCallbackListPool
	{
		// Token: 0x06000A5A RID: 2650 RVA: 0x0002EA90 File Offset: 0x0002CC90
		public EventCallbackList Get(EventCallbackList initializer)
		{
			bool flag = this.m_Stack.Count == 0;
			EventCallbackList eventCallbackList;
			if (flag)
			{
				bool flag2 = initializer != null;
				if (flag2)
				{
					eventCallbackList = new EventCallbackList(initializer);
				}
				else
				{
					eventCallbackList = new EventCallbackList();
				}
			}
			else
			{
				eventCallbackList = this.m_Stack.Pop();
				bool flag3 = initializer != null;
				if (flag3)
				{
					eventCallbackList.AddRange(initializer);
				}
			}
			return eventCallbackList;
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x0002EAF0 File Offset: 0x0002CCF0
		public void Release(EventCallbackList element)
		{
			element.Clear();
			this.m_Stack.Push(element);
		}

		// Token: 0x040005C2 RID: 1474
		private readonly Stack<EventCallbackList> m_Stack = new Stack<EventCallbackList>();
	}
}
