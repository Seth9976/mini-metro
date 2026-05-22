using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200016E RID: 366
	public class MouseCaptureOutEvent : MouseCaptureEventBase<MouseCaptureOutEvent>
	{
		// Token: 0x060009BC RID: 2492 RVA: 0x0002D312 File Offset: 0x0002B512
		static MouseCaptureOutEvent()
		{
			EventBase<MouseCaptureOutEvent>.SetCreateFunction(() => new MouseCaptureOutEvent());
		}
	}
}
