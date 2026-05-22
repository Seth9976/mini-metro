using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001BE RID: 446
	[EventCategory(EventCategory.EnterLeave)]
	public class MouseLeaveEvent : MouseEventBase<MouseLeaveEvent>
	{
		// Token: 0x06000B75 RID: 2933 RVA: 0x000313D1 File Offset: 0x0002F5D1
		static MouseLeaveEvent()
		{
			EventBase<MouseLeaveEvent>.SetCreateFunction(() => new MouseLeaveEvent());
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x000313EA File Offset: 0x0002F5EA
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x000313A1 File Offset: 0x0002F5A1
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.TricklesDown | EventBase.EventPropagation.Cancellable | EventBase.EventPropagation.IgnoreCompositeRoots;
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x000313FB File Offset: 0x0002F5FB
		public MouseLeaveEvent()
		{
			this.LocalInit();
		}
	}
}
