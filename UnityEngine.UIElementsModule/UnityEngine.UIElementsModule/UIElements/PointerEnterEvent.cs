using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001F3 RID: 499
	[EventCategory(EventCategory.EnterLeave)]
	public sealed class PointerEnterEvent : PointerEventBase<PointerEnterEvent>
	{
		// Token: 0x06000C97 RID: 3223 RVA: 0x00034325 File Offset: 0x00032525
		static PointerEnterEvent()
		{
			EventBase<PointerEnterEvent>.SetCreateFunction(() => new PointerEnterEvent());
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x0003433E File Offset: 0x0003253E
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x0003434F File Offset: 0x0003254F
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.TricklesDown | EventBase.EventPropagation.IgnoreCompositeRoots;
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x0003435B File Offset: 0x0003255B
		public PointerEnterEvent()
		{
			this.LocalInit();
		}
	}
}
