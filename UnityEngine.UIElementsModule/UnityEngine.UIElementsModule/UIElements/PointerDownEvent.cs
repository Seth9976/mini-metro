using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001E7 RID: 487
	public sealed class PointerDownEvent : PointerEventBase<PointerDownEvent>
	{
		// Token: 0x06000C66 RID: 3174 RVA: 0x00033D98 File Offset: 0x00031F98
		static PointerDownEvent()
		{
			EventBase<PointerDownEvent>.SetCreateFunction(() => new PointerDownEvent());
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x00033DB1 File Offset: 0x00031FB1
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x00033DC2 File Offset: 0x00031FC2
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown | EventBase.EventPropagation.Cancellable | EventBase.EventPropagation.SkipDisabledElements;
			((IPointerEventInternal)this).triggeredByOS = true;
			((IPointerEventInternal)this).recomputeTopElementUnderPointer = true;
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x00033DDE File Offset: 0x00031FDE
		public PointerDownEvent()
		{
			this.LocalInit();
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x00033DF0 File Offset: 0x00031FF0
		protected internal override void PostDispatch(IPanel panel)
		{
			bool flag = !base.isDefaultPrevented;
			if (flag)
			{
				bool flag2 = panel.ShouldSendCompatibilityMouseEvents(this);
				if (flag2)
				{
					using (MouseDownEvent pooled = MouseDownEvent.GetPooled(this))
					{
						pooled.target = base.target;
						pooled.target.SendEvent(pooled);
					}
				}
			}
			else
			{
				panel.PreventCompatibilityMouseEvents(base.pointerId);
			}
			base.PostDispatch(panel);
		}
	}
}
