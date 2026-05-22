using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001B8 RID: 440
	public class ContextClickEvent : MouseEventBase<ContextClickEvent>
	{
		// Token: 0x06000B5D RID: 2909 RVA: 0x0003122F File Offset: 0x0002F42F
		static ContextClickEvent()
		{
			EventBase<ContextClickEvent>.SetCreateFunction(() => new ContextClickEvent());
		}
	}
}
