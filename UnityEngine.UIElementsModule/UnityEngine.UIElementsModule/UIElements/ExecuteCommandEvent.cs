using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000179 RID: 377
	public class ExecuteCommandEvent : CommandEventBase<ExecuteCommandEvent>
	{
		// Token: 0x060009E1 RID: 2529 RVA: 0x0002D674 File Offset: 0x0002B874
		static ExecuteCommandEvent()
		{
			EventBase<ExecuteCommandEvent>.SetCreateFunction(() => new ExecuteCommandEvent());
		}
	}
}
