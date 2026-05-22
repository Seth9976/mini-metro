using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001F5 RID: 501
	[EventCategory(EventCategory.EnterLeave)]
	public sealed class PointerLeaveEvent : PointerEventBase<PointerLeaveEvent>
	{
		// Token: 0x06000C9E RID: 3230 RVA: 0x0003437F File Offset: 0x0003257F
		static PointerLeaveEvent()
		{
			EventBase<PointerLeaveEvent>.SetCreateFunction(() => new PointerLeaveEvent());
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x00034398 File Offset: 0x00032598
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x0003434F File Offset: 0x0003254F
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.TricklesDown | EventBase.EventPropagation.IgnoreCompositeRoots;
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x000343A9 File Offset: 0x000325A9
		public PointerLeaveEvent()
		{
			this.LocalInit();
		}
	}
}
