using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000177 RID: 375
	public class ValidateCommandEvent : CommandEventBase<ValidateCommandEvent>
	{
		// Token: 0x060009DC RID: 2524 RVA: 0x0002D63F File Offset: 0x0002B83F
		static ValidateCommandEvent()
		{
			EventBase<ValidateCommandEvent>.SetCreateFunction(() => new ValidateCommandEvent());
		}
	}
}
