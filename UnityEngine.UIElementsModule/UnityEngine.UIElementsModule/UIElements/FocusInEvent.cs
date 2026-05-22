using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000198 RID: 408
	public class FocusInEvent : FocusEventBase<FocusInEvent>
	{
		// Token: 0x06000AAD RID: 2733 RVA: 0x0002F75E File Offset: 0x0002D95E
		static FocusInEvent()
		{
			EventBase<FocusInEvent>.SetCreateFunction(() => new FocusInEvent());
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x0002F777 File Offset: 0x0002D977
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x0002F6C6 File Offset: 0x0002D8C6
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown;
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x0002F788 File Offset: 0x0002D988
		public FocusInEvent()
		{
			this.LocalInit();
		}
	}
}
