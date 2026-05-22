using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001B2 RID: 434
	public class MouseDownEvent : MouseEventBase<MouseDownEvent>
	{
		// Token: 0x06000B40 RID: 2880 RVA: 0x00031010 File Offset: 0x0002F210
		static MouseDownEvent()
		{
			EventBase<MouseDownEvent>.SetCreateFunction(() => new MouseDownEvent());
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x00031029 File Offset: 0x0002F229
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x0003103A File Offset: 0x0002F23A
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown | EventBase.EventPropagation.Cancellable | EventBase.EventPropagation.SkipDisabledElements;
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x00031046 File Offset: 0x0002F246
		public MouseDownEvent()
		{
			this.LocalInit();
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x00031058 File Offset: 0x0002F258
		private static MouseDownEvent MakeFromPointerEvent(IPointerEvent pointerEvent)
		{
			bool flag = pointerEvent != null && pointerEvent.button >= 0;
			if (flag)
			{
				PointerDeviceState.PressButton(PointerId.mousePointerId, pointerEvent.button);
			}
			return MouseEventBase<MouseDownEvent>.GetPooled(pointerEvent);
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x0003109C File Offset: 0x0002F29C
		internal static MouseDownEvent GetPooled(PointerDownEvent pointerEvent)
		{
			return MouseDownEvent.MakeFromPointerEvent(pointerEvent);
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x000310B4 File Offset: 0x0002F2B4
		internal static MouseDownEvent GetPooled(PointerMoveEvent pointerEvent)
		{
			return MouseDownEvent.MakeFromPointerEvent(pointerEvent);
		}
	}
}
