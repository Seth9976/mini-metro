using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001BC RID: 444
	[EventCategory(EventCategory.EnterLeave)]
	public class MouseEnterEvent : MouseEventBase<MouseEnterEvent>
	{
		// Token: 0x06000B6E RID: 2926 RVA: 0x00031377 File Offset: 0x0002F577
		static MouseEnterEvent()
		{
			EventBase<MouseEnterEvent>.SetCreateFunction(() => new MouseEnterEvent());
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x00031390 File Offset: 0x0002F590
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x000313A1 File Offset: 0x0002F5A1
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.TricklesDown | EventBase.EventPropagation.Cancellable | EventBase.EventPropagation.IgnoreCompositeRoots;
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x000313AD File Offset: 0x0002F5AD
		public MouseEnterEvent()
		{
			this.LocalInit();
		}
	}
}
