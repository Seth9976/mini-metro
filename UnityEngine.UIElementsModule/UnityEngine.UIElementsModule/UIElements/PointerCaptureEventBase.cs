using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements
{
	// Token: 0x02000168 RID: 360
	[EventCategory(EventCategory.Pointer)]
	public abstract class PointerCaptureEventBase<T> : EventBase<T>, IPointerCaptureEventInternal where T : PointerCaptureEventBase<T>, new()
	{
		// Token: 0x170001ED RID: 493
		// (set) Token: 0x060009A9 RID: 2473 RVA: 0x0002D1F8 File Offset: 0x0002B3F8
		private IEventHandler relatedTarget
		{
			[CompilerGenerated]
			set
			{
				this.<relatedTarget>k__BackingField = value;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060009AA RID: 2474 RVA: 0x0002D201 File Offset: 0x0002B401
		// (set) Token: 0x060009AB RID: 2475 RVA: 0x0002D209 File Offset: 0x0002B409
		public int pointerId { get; private set; }

		// Token: 0x060009AC RID: 2476 RVA: 0x0002D212 File Offset: 0x0002B412
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x0002D223 File Offset: 0x0002B423
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown;
			this.relatedTarget = null;
			this.pointerId = PointerId.invalidPointerId;
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x0002D244 File Offset: 0x0002B444
		public static T GetPooled(IEventHandler target, IEventHandler relatedTarget, int pointerId)
		{
			T pooled = EventBase<T>.GetPooled();
			pooled.target = target;
			pooled.relatedTarget = relatedTarget;
			pooled.pointerId = pointerId;
			return pooled;
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x0002D284 File Offset: 0x0002B484
		protected PointerCaptureEventBase()
		{
			this.LocalInit();
		}
	}
}
