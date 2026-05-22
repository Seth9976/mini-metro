using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001F1 RID: 497
	public sealed class ClickEvent : PointerEventBase<ClickEvent>
	{
		// Token: 0x06000C8F RID: 3215 RVA: 0x000342B3 File Offset: 0x000324B3
		static ClickEvent()
		{
			EventBase<ClickEvent>.SetCreateFunction(() => new ClickEvent());
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x000342CC File Offset: 0x000324CC
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x0003103A File Offset: 0x0002F23A
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown | EventBase.EventPropagation.Cancellable | EventBase.EventPropagation.SkipDisabledElements;
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x000342DD File Offset: 0x000324DD
		public ClickEvent()
		{
			this.LocalInit();
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x000342F0 File Offset: 0x000324F0
		internal static ClickEvent GetPooled(PointerUpEvent pointerEvent, int clickCount)
		{
			ClickEvent pooled = PointerEventBase<ClickEvent>.GetPooled(pointerEvent);
			pooled.clickCount = clickCount;
			return pooled;
		}
	}
}
