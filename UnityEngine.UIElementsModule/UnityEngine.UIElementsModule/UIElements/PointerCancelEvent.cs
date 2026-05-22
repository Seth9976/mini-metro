using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001EF RID: 495
	public sealed class PointerCancelEvent : PointerEventBase<PointerCancelEvent>
	{
		// Token: 0x06000C87 RID: 3207 RVA: 0x0003419F File Offset: 0x0003239F
		static PointerCancelEvent()
		{
			EventBase<PointerCancelEvent>.SetCreateFunction(() => new PointerCancelEvent());
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x000341B8 File Offset: 0x000323B8
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x000341C9 File Offset: 0x000323C9
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown | EventBase.EventPropagation.SkipDisabledElements;
			((IPointerEventInternal)this).triggeredByOS = true;
			((IPointerEventInternal)this).recomputeTopElementUnderPointer = true;
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x000341E5 File Offset: 0x000323E5
		public PointerCancelEvent()
		{
			this.LocalInit();
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x000341F8 File Offset: 0x000323F8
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
					base.target.SendEvent(pooled);
				}
			}
			base.PostDispatch(panel);
			panel.ActivateCompatibilityMouseEvents(base.pointerId);
		}
	}
}
