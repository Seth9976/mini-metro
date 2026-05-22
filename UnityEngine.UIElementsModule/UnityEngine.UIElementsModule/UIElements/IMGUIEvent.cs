using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200020C RID: 524
	[EventCategory(EventCategory.IMGUI)]
	public class IMGUIEvent : EventBase<IMGUIEvent>
	{
		// Token: 0x06000CE9 RID: 3305 RVA: 0x000348F1 File Offset: 0x00032AF1
		static IMGUIEvent()
		{
			EventBase<IMGUIEvent>.SetCreateFunction(() => new IMGUIEvent());
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x0003490C File Offset: 0x00032B0C
		public static IMGUIEvent GetPooled(Event systemEvent)
		{
			IMGUIEvent pooled = EventBase<IMGUIEvent>.GetPooled();
			pooled.imguiEvent = systemEvent;
			return pooled;
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x0003492D File Offset: 0x00032B2D
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x000311E5 File Offset: 0x0002F3E5
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown | EventBase.EventPropagation.Cancellable;
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x0003493E File Offset: 0x00032B3E
		public IMGUIEvent()
		{
			this.LocalInit();
		}
	}
}
