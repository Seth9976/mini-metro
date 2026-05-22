using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001DA RID: 474
	public class DetachFromPanelEvent : PanelChangedEventBase<DetachFromPanelEvent>
	{
		// Token: 0x06000BDE RID: 3038 RVA: 0x00032281 File Offset: 0x00030481
		static DetachFromPanelEvent()
		{
			EventBase<DetachFromPanelEvent>.SetCreateFunction(() => new DetachFromPanelEvent());
		}
	}
}
