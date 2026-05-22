using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001ED RID: 493
	public sealed class PointerUpEvent : PointerEventBase<PointerUpEvent>
	{
		// Token: 0x06000C7F RID: 3199 RVA: 0x000340A8 File Offset: 0x000322A8
		static PointerUpEvent()
		{
			EventBase<PointerUpEvent>.SetCreateFunction(() => new PointerUpEvent());
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x000340C1 File Offset: 0x000322C1
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x00033DC2 File Offset: 0x00031FC2
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown | EventBase.EventPropagation.Cancellable | EventBase.EventPropagation.SkipDisabledElements;
			((IPointerEventInternal)this).triggeredByOS = true;
			((IPointerEventInternal)this).recomputeTopElementUnderPointer = true;
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x000340D2 File Offset: 0x000322D2
		public PointerUpEvent()
		{
			this.LocalInit();
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x000340E4 File Offset: 0x000322E4
		protected internal override void PostDispatch(IPanel panel)
		{
			bool flag = PointerType.IsDirectManipulationDevice(base.pointerType);
			if (flag)
			{
				panel.ReleasePointer(base.pointerId);
				BaseVisualElementPanel baseVisualElementPanel = panel as BaseVisualElementPanel;
				if (baseVisualElementPanel != null)
				{
					baseVisualElementPanel.ClearCachedElementUnderPointer(base.pointerId, this);
				}
			}
			bool flag2 = panel.ShouldSendCompatibilityMouseEvents(this);
			if (flag2)
			{
				using (MouseUpEvent pooled = MouseUpEvent.GetPooled(this))
				{
					pooled.target = base.target;
					pooled.target.SendEvent(pooled);
				}
			}
			base.PostDispatch(panel);
			panel.ActivateCompatibilityMouseEvents(base.pointerId);
		}
	}
}
