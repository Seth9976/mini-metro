using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001B6 RID: 438
	[EventCategory(EventCategory.PointerMove)]
	public class MouseMoveEvent : MouseEventBase<MouseMoveEvent>
	{
		// Token: 0x06000B55 RID: 2901 RVA: 0x000311BB File Offset: 0x0002F3BB
		static MouseMoveEvent()
		{
			EventBase<MouseMoveEvent>.SetCreateFunction(() => new MouseMoveEvent());
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x000311D4 File Offset: 0x0002F3D4
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x000311E5 File Offset: 0x0002F3E5
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown | EventBase.EventPropagation.Cancellable;
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x000311F0 File Offset: 0x0002F3F0
		public MouseMoveEvent()
		{
			this.LocalInit();
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x00031204 File Offset: 0x0002F404
		internal static MouseMoveEvent GetPooled(PointerMoveEvent pointerEvent)
		{
			return MouseEventBase<MouseMoveEvent>.GetPooled(pointerEvent);
		}
	}
}
