using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000193 RID: 403
	[EventCategory(EventCategory.Focus)]
	public abstract class FocusEventBase<T> : EventBase<T> where T : FocusEventBase<T>, new()
	{
		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000A94 RID: 2708 RVA: 0x0002F5B4 File Offset: 0x0002D7B4
		// (set) Token: 0x06000A95 RID: 2709 RVA: 0x0002F5BC File Offset: 0x0002D7BC
		public Focusable relatedTarget { get; private set; }

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000A96 RID: 2710 RVA: 0x0002F5C5 File Offset: 0x0002D7C5
		// (set) Token: 0x06000A97 RID: 2711 RVA: 0x0002F5CD File Offset: 0x0002D7CD
		public FocusChangeDirection direction { get; private set; }

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000A98 RID: 2712 RVA: 0x0002F5D6 File Offset: 0x0002D7D6
		// (set) Token: 0x06000A99 RID: 2713 RVA: 0x0002F5DE File Offset: 0x0002D7DE
		private protected FocusController focusController { protected get; private set; }

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000A9A RID: 2714 RVA: 0x0002F5E7 File Offset: 0x0002D7E7
		// (set) Token: 0x06000A9B RID: 2715 RVA: 0x0002F5EF File Offset: 0x0002D7EF
		internal bool IsFocusDelegated { get; private set; }

		// Token: 0x06000A9C RID: 2716 RVA: 0x0002F5F8 File Offset: 0x0002D7F8
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x0002F609 File Offset: 0x0002D809
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.TricklesDown;
			this.relatedTarget = null;
			this.direction = FocusChangeDirection.unspecified;
			this.focusController = null;
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x0002F630 File Offset: 0x0002D830
		public static T GetPooled(IEventHandler target, Focusable relatedTarget, FocusChangeDirection direction, FocusController focusController, bool bIsFocusDelegated = false)
		{
			T pooled = EventBase<T>.GetPooled();
			pooled.target = target;
			pooled.relatedTarget = relatedTarget;
			pooled.direction = direction;
			pooled.focusController = focusController;
			pooled.IsFocusDelegated = bIsFocusDelegated;
			return pooled;
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x0002F68B File Offset: 0x0002D88B
		protected FocusEventBase()
		{
			this.LocalInit();
		}
	}
}
