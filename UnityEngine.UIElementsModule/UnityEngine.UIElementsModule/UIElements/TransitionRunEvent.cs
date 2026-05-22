using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000204 RID: 516
	public sealed class TransitionRunEvent : TransitionEventBase<TransitionRunEvent>
	{
		// Token: 0x06000CD5 RID: 3285 RVA: 0x0003481D File Offset: 0x00032A1D
		static TransitionRunEvent()
		{
			EventBase<TransitionRunEvent>.SetCreateFunction(() => new TransitionRunEvent());
		}
	}
}
