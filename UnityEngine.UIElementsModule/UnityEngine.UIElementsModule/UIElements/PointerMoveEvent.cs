using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001E9 RID: 489
	[EventCategory(EventCategory.PointerMove)]
	public sealed class PointerMoveEvent : PointerEventBase<PointerMoveEvent>
	{
		// Token: 0x06000C6E RID: 3182 RVA: 0x00033E87 File Offset: 0x00032087
		static PointerMoveEvent()
		{
			EventBase<PointerMoveEvent>.SetCreateFunction(() => new PointerMoveEvent());
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000C6F RID: 3183 RVA: 0x00033EA0 File Offset: 0x000320A0
		// (set) Token: 0x06000C70 RID: 3184 RVA: 0x00033EA8 File Offset: 0x000320A8
		internal bool isHandledByDraggable { get; set; }

		// Token: 0x06000C71 RID: 3185 RVA: 0x00033EB1 File Offset: 0x000320B1
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x00033EC2 File Offset: 0x000320C2
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown | EventBase.EventPropagation.Cancellable;
			((IPointerEventInternal)this).triggeredByOS = true;
			((IPointerEventInternal)this).recomputeTopElementUnderPointer = true;
			this.isHandledByDraggable = false;
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x00033EE5 File Offset: 0x000320E5
		public PointerMoveEvent()
		{
			this.LocalInit();
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x00033EF8 File Offset: 0x000320F8
		protected internal override void PostDispatch(IPanel panel)
		{
			bool flag = panel.ShouldSendCompatibilityMouseEvents(this);
			if (flag)
			{
				bool flag2 = base.imguiEvent != null && base.imguiEvent.rawType == EventType.MouseDown;
				if (flag2)
				{
					using (MouseDownEvent pooled = MouseDownEvent.GetPooled(this))
					{
						pooled.target = base.target;
						pooled.target.SendEvent(pooled);
					}
				}
				else
				{
					bool flag3 = base.imguiEvent != null && base.imguiEvent.rawType == EventType.MouseUp;
					if (flag3)
					{
						using (MouseUpEvent pooled2 = MouseUpEvent.GetPooled(this))
						{
							pooled2.target = base.target;
							pooled2.target.SendEvent(pooled2);
						}
					}
					else
					{
						using (MouseMoveEvent pooled3 = MouseMoveEvent.GetPooled(this))
						{
							pooled3.target = base.target;
							pooled3.target.SendEvent(pooled3);
						}
					}
				}
			}
			base.PostDispatch(panel);
		}
	}
}
