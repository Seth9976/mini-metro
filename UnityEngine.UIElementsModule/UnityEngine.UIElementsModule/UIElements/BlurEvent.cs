using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000196 RID: 406
	public class BlurEvent : FocusEventBase<BlurEvent>
	{
		// Token: 0x06000AA7 RID: 2727 RVA: 0x0002F6F5 File Offset: 0x0002D8F5
		static BlurEvent()
		{
			EventBase<BlurEvent>.SetCreateFunction(() => new BlurEvent());
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x0002F710 File Offset: 0x0002D910
		protected internal override void PreDispatch(IPanel panel)
		{
			base.PreDispatch(panel);
			bool flag = base.relatedTarget == null;
			if (flag)
			{
				base.focusController.ProcessPendingFocusChange(null);
			}
		}
	}
}
