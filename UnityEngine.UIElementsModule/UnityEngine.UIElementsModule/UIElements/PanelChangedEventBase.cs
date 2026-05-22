using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001D7 RID: 471
	[EventCategory(EventCategory.ChangePanel)]
	public abstract class PanelChangedEventBase<T> : EventBase<T> where T : PanelChangedEventBase<T>, new()
	{
		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000BD1 RID: 3025 RVA: 0x000321C1 File Offset: 0x000303C1
		// (set) Token: 0x06000BD2 RID: 3026 RVA: 0x000321C9 File Offset: 0x000303C9
		public IPanel originPanel { get; private set; }

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000BD3 RID: 3027 RVA: 0x000321D2 File Offset: 0x000303D2
		// (set) Token: 0x06000BD4 RID: 3028 RVA: 0x000321DA File Offset: 0x000303DA
		public IPanel destinationPanel { get; private set; }

		// Token: 0x06000BD5 RID: 3029 RVA: 0x000321E3 File Offset: 0x000303E3
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x000321F4 File Offset: 0x000303F4
		private void LocalInit()
		{
			this.originPanel = null;
			this.destinationPanel = null;
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x00032208 File Offset: 0x00030408
		public static T GetPooled(IPanel originPanel, IPanel destinationPanel)
		{
			T pooled = EventBase<T>.GetPooled();
			pooled.originPanel = originPanel;
			pooled.destinationPanel = destinationPanel;
			return pooled;
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x0003223B File Offset: 0x0003043B
		protected PanelChangedEventBase()
		{
			this.LocalInit();
		}
	}
}
