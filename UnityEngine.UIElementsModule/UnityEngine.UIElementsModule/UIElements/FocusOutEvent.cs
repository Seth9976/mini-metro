using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000194 RID: 404
	public class FocusOutEvent : FocusEventBase<FocusOutEvent>
	{
		// Token: 0x06000AA0 RID: 2720 RVA: 0x0002F69C File Offset: 0x0002D89C
		static FocusOutEvent()
		{
			EventBase<FocusOutEvent>.SetCreateFunction(() => new FocusOutEvent());
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x0002F6B5 File Offset: 0x0002D8B5
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x0002F6C6 File Offset: 0x0002D8C6
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown;
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x0002F6D1 File Offset: 0x0002D8D1
		public FocusOutEvent()
		{
			this.LocalInit();
		}
	}
}
