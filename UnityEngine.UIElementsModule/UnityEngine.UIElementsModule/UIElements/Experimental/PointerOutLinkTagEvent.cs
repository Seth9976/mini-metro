using System;

namespace UnityEngine.UIElements.Experimental
{
	// Token: 0x02000427 RID: 1063
	[EventCategory(EventCategory.EnterLeave)]
	public class PointerOutLinkTagEvent : PointerEventBase<PointerOutLinkTagEvent>
	{
		// Token: 0x06001C3B RID: 7227 RVA: 0x000858AE File Offset: 0x00083AAE
		static PointerOutLinkTagEvent()
		{
			EventBase<PointerOutLinkTagEvent>.SetCreateFunction(() => new PointerOutLinkTagEvent());
		}

		// Token: 0x06001C3C RID: 7228 RVA: 0x000858C7 File Offset: 0x00083AC7
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06001C3D RID: 7229 RVA: 0x0002F6C6 File Offset: 0x0002D8C6
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown;
		}

		// Token: 0x06001C3E RID: 7230 RVA: 0x000858D8 File Offset: 0x00083AD8
		public static PointerOutLinkTagEvent GetPooled(IPointerEvent evt, string linkID)
		{
			return PointerEventBase<PointerOutLinkTagEvent>.GetPooled(evt);
		}

		// Token: 0x06001C3F RID: 7231 RVA: 0x000858F2 File Offset: 0x00083AF2
		public PointerOutLinkTagEvent()
		{
			this.LocalInit();
		}
	}
}
