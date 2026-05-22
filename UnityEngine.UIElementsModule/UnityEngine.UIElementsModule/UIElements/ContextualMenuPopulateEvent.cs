using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001C8 RID: 456
	public class ContextualMenuPopulateEvent : MouseEventBase<ContextualMenuPopulateEvent>
	{
		// Token: 0x06000B97 RID: 2967 RVA: 0x000315EF File Offset: 0x0002F7EF
		static ContextualMenuPopulateEvent()
		{
			EventBase<ContextualMenuPopulateEvent>.SetCreateFunction(() => new ContextualMenuPopulateEvent());
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000B98 RID: 2968 RVA: 0x00031608 File Offset: 0x0002F808
		// (set) Token: 0x06000B99 RID: 2969 RVA: 0x00031610 File Offset: 0x0002F810
		public DropdownMenu menu { get; private set; }

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000B9A RID: 2970 RVA: 0x00031619 File Offset: 0x0002F819
		// (set) Token: 0x06000B9B RID: 2971 RVA: 0x00031621 File Offset: 0x0002F821
		public EventBase triggerEvent { get; private set; }

		// Token: 0x06000B9C RID: 2972 RVA: 0x0003162C File Offset: 0x0002F82C
		public static ContextualMenuPopulateEvent GetPooled(EventBase triggerEvent, DropdownMenu menu, IEventHandler target, ContextualMenuManager menuManager)
		{
			ContextualMenuPopulateEvent pooled = EventBase<ContextualMenuPopulateEvent>.GetPooled(triggerEvent);
			bool flag = triggerEvent != null;
			if (flag)
			{
				triggerEvent.Acquire();
				pooled.triggerEvent = triggerEvent;
				IMouseEvent mouseEvent = triggerEvent as IMouseEvent;
				bool flag2 = mouseEvent != null;
				if (flag2)
				{
					pooled.modifiers = mouseEvent.modifiers;
					pooled.mousePosition = mouseEvent.mousePosition;
					pooled.localMousePosition = mouseEvent.mousePosition;
					pooled.mouseDelta = mouseEvent.mouseDelta;
					pooled.button = mouseEvent.button;
					pooled.clickCount = mouseEvent.clickCount;
				}
				else
				{
					IPointerEvent pointerEvent = triggerEvent as IPointerEvent;
					bool flag3 = pointerEvent != null;
					if (flag3)
					{
						pooled.modifiers = pointerEvent.modifiers;
						pooled.mousePosition = pointerEvent.position;
						pooled.localMousePosition = pointerEvent.position;
						pooled.mouseDelta = pointerEvent.deltaPosition;
						pooled.button = pointerEvent.button;
						pooled.clickCount = pointerEvent.clickCount;
					}
				}
				IMouseEventInternal mouseEventInternal = triggerEvent as IMouseEventInternal;
				bool flag4 = mouseEventInternal != null;
				if (flag4)
				{
					((IMouseEventInternal)pooled).triggeredByOS = mouseEventInternal.triggeredByOS;
				}
				else
				{
					IPointerEventInternal pointerEventInternal = triggerEvent as IPointerEventInternal;
					bool flag5 = pointerEventInternal != null;
					if (flag5)
					{
						((IMouseEventInternal)pooled).triggeredByOS = pointerEventInternal.triggeredByOS;
					}
				}
			}
			pooled.target = target;
			pooled.menu = menu;
			pooled.m_ContextualMenuManager = menuManager;
			return pooled;
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x0003179F File Offset: 0x0002F99F
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x000317B0 File Offset: 0x0002F9B0
		private void LocalInit()
		{
			this.menu = null;
			this.m_ContextualMenuManager = null;
			bool flag = this.triggerEvent != null;
			if (flag)
			{
				this.triggerEvent.Dispose();
				this.triggerEvent = null;
			}
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x000317F0 File Offset: 0x0002F9F0
		public ContextualMenuPopulateEvent()
		{
			this.LocalInit();
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x00031804 File Offset: 0x0002FA04
		protected internal override void PostDispatch(IPanel panel)
		{
			bool flag = !base.isDefaultPrevented && this.m_ContextualMenuManager != null;
			if (flag)
			{
				this.menu.PrepareForDisplay(this.triggerEvent);
				this.m_ContextualMenuManager.DoDisplayMenu(this.menu, this.triggerEvent);
			}
			base.PostDispatch(panel);
		}

		// Token: 0x04000605 RID: 1541
		private ContextualMenuManager m_ContextualMenuManager;
	}
}
