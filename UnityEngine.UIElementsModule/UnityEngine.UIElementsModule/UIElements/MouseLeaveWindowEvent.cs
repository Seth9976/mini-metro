using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001C2 RID: 450
	[EventCategory(EventCategory.EnterLeaveWindow)]
	public class MouseLeaveWindowEvent : MouseEventBase<MouseLeaveWindowEvent>
	{
		// Token: 0x06000B84 RID: 2948 RVA: 0x000314B9 File Offset: 0x0002F6B9
		static MouseLeaveWindowEvent()
		{
			EventBase<MouseLeaveWindowEvent>.SetCreateFunction(() => new MouseLeaveWindowEvent());
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x000314D2 File Offset: 0x0002F6D2
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x000314E3 File Offset: 0x0002F6E3
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Cancellable;
			((IMouseEventInternal)this).recomputeTopElementUnderMouse = false;
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x000314F6 File Offset: 0x0002F6F6
		public MouseLeaveWindowEvent()
		{
			this.LocalInit();
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x00031508 File Offset: 0x0002F708
		public new static MouseLeaveWindowEvent GetPooled(Event systemEvent)
		{
			bool flag = systemEvent != null;
			if (flag)
			{
				PointerDeviceState.ReleaseAllButtons(PointerId.mousePointerId);
			}
			return MouseEventBase<MouseLeaveWindowEvent>.GetPooled(systemEvent);
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x00031534 File Offset: 0x0002F734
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
