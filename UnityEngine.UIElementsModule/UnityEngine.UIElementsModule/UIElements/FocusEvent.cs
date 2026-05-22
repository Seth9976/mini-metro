using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200019A RID: 410
	public class FocusEvent : FocusEventBase<FocusEvent>
	{
		// Token: 0x06000AB4 RID: 2740 RVA: 0x0002F7AC File Offset: 0x0002D9AC
		static FocusEvent()
		{
			EventBase<FocusEvent>.SetCreateFunction(() => new FocusEvent());
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x0002F7C5 File Offset: 0x0002D9C5
		protected internal override void PreDispatch(IPanel panel)
		{
			base.PreDispatch(panel);
			base.focusController.ProcessPendingFocusChange(base.target as Focusable);
		}
	}
}
