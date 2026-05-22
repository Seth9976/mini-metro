using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001C0 RID: 448
	[EventCategory(EventCategory.EnterLeaveWindow)]
	public class MouseEnterWindowEvent : MouseEventBase<MouseEnterWindowEvent>
	{
		// Token: 0x06000B7C RID: 2940 RVA: 0x0003141F File Offset: 0x0002F61F
		static MouseEnterWindowEvent()
		{
			EventBase<MouseEnterWindowEvent>.SetCreateFunction(() => new MouseEnterWindowEvent());
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x00031438 File Offset: 0x0002F638
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x00031449 File Offset: 0x0002F649
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Cancellable;
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x00031454 File Offset: 0x0002F654
		public MouseEnterWindowEvent()
		{
			this.LocalInit();
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x00031468 File Offset: 0x0002F668
		protected internal override void PostDispatch(IPanel panel)
		{
			EventBase eventBase = ((IMouseEventInternal)this).sourcePointerEvent as EventBase;
			bool flag = eventBase == null;
			if (flag)
			{
				BaseVisualElementPanel baseVisualElementPanel = panel as BaseVisualElementPanel;
				if (baseVisualElementPanel != null)
				{
					baseVisualElementPanel.CommitElementUnderPointers();
				}
			}
			base.PostDispatch(panel);
		}
	}
}
