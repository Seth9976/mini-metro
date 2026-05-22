using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000172 RID: 370
	[EventCategory(EventCategory.ChangeValue)]
	public class ChangeEvent<T> : EventBase<ChangeEvent<T>>
	{
		// Token: 0x060009C6 RID: 2502 RVA: 0x0002D37C File Offset: 0x0002B57C
		static ChangeEvent()
		{
			EventBase<ChangeEvent<T>>.SetCreateFunction(() => new ChangeEvent<T>());
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060009C7 RID: 2503 RVA: 0x0002D395 File Offset: 0x0002B595
		// (set) Token: 0x060009C8 RID: 2504 RVA: 0x0002D39D File Offset: 0x0002B59D
		public T previousValue { get; protected set; }

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060009C9 RID: 2505 RVA: 0x0002D3A6 File Offset: 0x0002B5A6
		// (set) Token: 0x060009CA RID: 2506 RVA: 0x0002D3AE File Offset: 0x0002B5AE
		public T newValue { get; protected set; }

		// Token: 0x060009CB RID: 2507 RVA: 0x0002D3B7 File Offset: 0x0002B5B7
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x0002D3C8 File Offset: 0x0002B5C8
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown;
			this.previousValue = default(T);
			this.newValue = default(T);
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x0002D400 File Offset: 0x0002B600
		public static ChangeEvent<T> GetPooled(T previousValue, T newValue)
		{
			ChangeEvent<T> pooled = EventBase<ChangeEvent<T>>.GetPooled();
			pooled.previousValue = previousValue;
			pooled.newValue = newValue;
			return pooled;
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x0002D429 File Offset: 0x0002B629
		public ChangeEvent()
		{
			this.LocalInit();
		}
	}
}
