using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001AA RID: 426
	[EventCategory(EventCategory.Geometry)]
	public class GeometryChangedEvent : EventBase<GeometryChangedEvent>
	{
		// Token: 0x06000AF2 RID: 2802 RVA: 0x0003044D File Offset: 0x0002E64D
		static GeometryChangedEvent()
		{
			EventBase<GeometryChangedEvent>.SetCreateFunction(() => new GeometryChangedEvent());
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x00030468 File Offset: 0x0002E668
		public static GeometryChangedEvent GetPooled(Rect oldRect, Rect newRect)
		{
			GeometryChangedEvent pooled = EventBase<GeometryChangedEvent>.GetPooled();
			pooled.oldRect = oldRect;
			pooled.newRect = newRect;
			return pooled;
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x00030491 File Offset: 0x0002E691
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x000304A2 File Offset: 0x0002E6A2
		private void LocalInit()
		{
			this.oldRect = Rect.zero;
			this.newRect = Rect.zero;
			this.layoutPass = 0;
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000AF6 RID: 2806 RVA: 0x000304C5 File Offset: 0x0002E6C5
		// (set) Token: 0x06000AF7 RID: 2807 RVA: 0x000304CD File Offset: 0x0002E6CD
		public Rect oldRect { get; private set; }

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000AF8 RID: 2808 RVA: 0x000304D6 File Offset: 0x0002E6D6
		// (set) Token: 0x06000AF9 RID: 2809 RVA: 0x000304DE File Offset: 0x0002E6DE
		public Rect newRect { get; private set; }

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000AFA RID: 2810 RVA: 0x000304E7 File Offset: 0x0002E6E7
		// (set) Token: 0x06000AFB RID: 2811 RVA: 0x000304EF File Offset: 0x0002E6EF
		internal int layoutPass { get; set; }

		// Token: 0x06000AFC RID: 2812 RVA: 0x000304F8 File Offset: 0x0002E6F8
		public GeometryChangedEvent()
		{
			this.LocalInit();
		}
	}
}
