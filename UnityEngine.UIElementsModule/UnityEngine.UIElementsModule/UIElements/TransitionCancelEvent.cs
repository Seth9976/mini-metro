using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200020A RID: 522
	public sealed class TransitionCancelEvent : TransitionEventBase<TransitionCancelEvent>
	{
		// Token: 0x06000CE4 RID: 3300 RVA: 0x000348BC File Offset: 0x00032ABC
		static TransitionCancelEvent()
		{
			EventBase<TransitionCancelEvent>.SetCreateFunction(() => new TransitionCancelEvent());
		}
	}
}
