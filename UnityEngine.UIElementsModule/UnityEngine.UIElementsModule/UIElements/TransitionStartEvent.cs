using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000206 RID: 518
	public sealed class TransitionStartEvent : TransitionEventBase<TransitionStartEvent>
	{
		// Token: 0x06000CDA RID: 3290 RVA: 0x00034852 File Offset: 0x00032A52
		static TransitionStartEvent()
		{
			EventBase<TransitionStartEvent>.SetCreateFunction(() => new TransitionStartEvent());
		}
	}
}
