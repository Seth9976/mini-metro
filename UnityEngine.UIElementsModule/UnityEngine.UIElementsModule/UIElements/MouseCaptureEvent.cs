using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000170 RID: 368
	public class MouseCaptureEvent : MouseCaptureEventBase<MouseCaptureEvent>
	{
		// Token: 0x060009C1 RID: 2497 RVA: 0x0002D347 File Offset: 0x0002B547
		static MouseCaptureEvent()
		{
			EventBase<MouseCaptureEvent>.SetCreateFunction(() => new MouseCaptureEvent());
		}
	}
}
