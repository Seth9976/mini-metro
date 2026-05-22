using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000169 RID: 361
	public class PointerCaptureOutEvent : PointerCaptureEventBase<PointerCaptureOutEvent>
	{
		// Token: 0x060009B0 RID: 2480 RVA: 0x0002D295 File Offset: 0x0002B495
		static PointerCaptureOutEvent()
		{
			EventBase<PointerCaptureOutEvent>.SetCreateFunction(() => new PointerCaptureOutEvent());
		}
	}
}
