using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000208 RID: 520
	public sealed class TransitionEndEvent : TransitionEventBase<TransitionEndEvent>
	{
		// Token: 0x06000CDF RID: 3295 RVA: 0x00034887 File Offset: 0x00032A87
		static TransitionEndEvent()
		{
			EventBase<TransitionEndEvent>.SetCreateFunction(() => new TransitionEndEvent());
		}
	}
}
