using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001B4 RID: 436
	public class MouseUpEvent : MouseEventBase<MouseUpEvent>
	{
		// Token: 0x06000B4A RID: 2890 RVA: 0x000310DF File Offset: 0x0002F2DF
		static MouseUpEvent()
		{
			EventBase<MouseUpEvent>.SetCreateFunction(() => new MouseUpEvent());
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x000310F8 File Offset: 0x0002F2F8
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x0003103A File Offset: 0x0002F23A
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown | EventBase.EventPropagation.Cancellable | EventBase.EventPropagation.SkipDisabledElements;
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x00031109 File Offset: 0x0002F309
		public MouseUpEvent()
		{
			this.LocalInit();
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x0003111C File Offset: 0x0002F31C
		private static MouseUpEvent MakeFromPointerEvent(IPointerEvent pointerEvent)
		{
			bool flag = pointerEvent != null && pointerEvent.button >= 0;
			if (flag)
			{
				PointerDeviceState.ReleaseButton(PointerId.mousePointerId, pointerEvent.button);
			}
			return MouseEventBase<MouseUpEvent>.GetPooled(pointerEvent);
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x00031160 File Offset: 0x0002F360
		internal static MouseUpEvent GetPooled(PointerUpEvent pointerEvent)
		{
			return MouseUpEvent.MakeFromPointerEvent(pointerEvent);
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x00031178 File Offset: 0x0002F378
		internal static MouseUpEvent GetPooled(PointerMoveEvent pointerEvent)
		{
			return MouseUpEvent.MakeFromPointerEvent(pointerEvent);
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x00031190 File Offset: 0x0002F390
		internal static MouseUpEvent GetPooled(PointerCancelEvent pointerEvent)
		{
			return MouseUpEvent.MakeFromPointerEvent(pointerEvent);
		}
	}
}
