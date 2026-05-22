using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001D8 RID: 472
	public class AttachToPanelEvent : PanelChangedEventBase<AttachToPanelEvent>
	{
		// Token: 0x06000BD9 RID: 3033 RVA: 0x0003224C File Offset: 0x0003044C
		static AttachToPanelEvent()
		{
			EventBase<AttachToPanelEvent>.SetCreateFunction(() => new AttachToPanelEvent());
		}
	}
}
