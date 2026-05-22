using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001EB RID: 491
	public sealed class PointerStationaryEvent : PointerEventBase<PointerStationaryEvent>
	{
		// Token: 0x06000C78 RID: 3192 RVA: 0x0003403F File Offset: 0x0003223F
		static PointerStationaryEvent()
		{
			EventBase<PointerStationaryEvent>.SetCreateFunction(() => new PointerStationaryEvent());
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x00034058 File Offset: 0x00032258
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x00034069 File Offset: 0x00032269
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown | EventBase.EventPropagation.Cancellable;
			((IPointerEventInternal)this).triggeredByOS = true;
			((IPointerEventInternal)this).recomputeTopElementUnderPointer = true;
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x00034084 File Offset: 0x00032284
		public PointerStationaryEvent()
		{
			this.LocalInit();
		}
	}
}
