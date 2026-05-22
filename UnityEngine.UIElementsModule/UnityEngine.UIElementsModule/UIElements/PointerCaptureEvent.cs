using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200016B RID: 363
	public class PointerCaptureEvent : PointerCaptureEventBase<PointerCaptureEvent>
	{
		// Token: 0x060009B5 RID: 2485 RVA: 0x0002D2CA File Offset: 0x0002B4CA
		static PointerCaptureEvent()
		{
			EventBase<PointerCaptureEvent>.SetCreateFunction(() => new PointerCaptureEvent());
		}
	}
}
