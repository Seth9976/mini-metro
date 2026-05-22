using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001BA RID: 442
	public class WheelEvent : MouseEventBase<WheelEvent>
	{
		// Token: 0x06000B62 RID: 2914 RVA: 0x00031264 File Offset: 0x0002F464
		static WheelEvent()
		{
			EventBase<WheelEvent>.SetCreateFunction(() => new WheelEvent());
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000B63 RID: 2915 RVA: 0x0003127D File Offset: 0x0002F47D
		// (set) Token: 0x06000B64 RID: 2916 RVA: 0x00031285 File Offset: 0x0002F485
		public Vector3 delta { get; private set; }

		// Token: 0x06000B65 RID: 2917 RVA: 0x00031290 File Offset: 0x0002F490
		public new static WheelEvent GetPooled(Event systemEvent)
		{
			WheelEvent pooled = MouseEventBase<WheelEvent>.GetPooled(systemEvent);
			pooled.imguiEvent = systemEvent;
			bool flag = systemEvent != null;
			if (flag)
			{
				pooled.delta = systemEvent.delta;
			}
			return pooled;
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x000312D0 File Offset: 0x0002F4D0
		internal static WheelEvent GetPooled(Vector3 delta, Vector3 mousePosition, EventModifiers modifiers = EventModifiers.None)
		{
			WheelEvent pooled = EventBase<WheelEvent>.GetPooled();
			pooled.delta = delta;
			pooled.mousePosition = mousePosition;
			pooled.modifiers = modifiers;
			return pooled;
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x00031308 File Offset: 0x0002F508
		internal static WheelEvent GetPooled(Vector3 delta, IPointerEvent pointerEvent)
		{
			WheelEvent pooled = MouseEventBase<WheelEvent>.GetPooled(pointerEvent);
			pooled.delta = delta;
			return pooled;
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x0003132A File Offset: 0x0002F52A
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x0003133B File Offset: 0x0002F53B
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown | EventBase.EventPropagation.Cancellable | EventBase.EventPropagation.SkipDisabledElements;
			this.delta = Vector3.zero;
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x00031353 File Offset: 0x0002F553
		public WheelEvent()
		{
			this.LocalInit();
		}
	}
}
