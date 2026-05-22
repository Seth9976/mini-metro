using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001B1 RID: 433
	[EventCategory(EventCategory.Pointer)]
	public abstract class MouseEventBase<T> : EventBase<T>, IMouseEvent, IMouseEventInternal where T : MouseEventBase<T>, new()
	{
		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000B1D RID: 2845 RVA: 0x000309E5 File Offset: 0x0002EBE5
		// (set) Token: 0x06000B1E RID: 2846 RVA: 0x000309ED File Offset: 0x0002EBED
		public EventModifiers modifiers { get; protected set; }

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000B1F RID: 2847 RVA: 0x000309F6 File Offset: 0x0002EBF6
		// (set) Token: 0x06000B20 RID: 2848 RVA: 0x000309FE File Offset: 0x0002EBFE
		public Vector2 mousePosition { get; protected set; }

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000B21 RID: 2849 RVA: 0x00030A07 File Offset: 0x0002EC07
		// (set) Token: 0x06000B22 RID: 2850 RVA: 0x00030A0F File Offset: 0x0002EC0F
		public Vector2 localMousePosition { get; internal set; }

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000B23 RID: 2851 RVA: 0x00030A18 File Offset: 0x0002EC18
		// (set) Token: 0x06000B24 RID: 2852 RVA: 0x00030A20 File Offset: 0x0002EC20
		public Vector2 mouseDelta { get; protected set; }

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000B25 RID: 2853 RVA: 0x00030A29 File Offset: 0x0002EC29
		// (set) Token: 0x06000B26 RID: 2854 RVA: 0x00030A31 File Offset: 0x0002EC31
		public int clickCount { get; protected set; }

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000B27 RID: 2855 RVA: 0x00030A3A File Offset: 0x0002EC3A
		// (set) Token: 0x06000B28 RID: 2856 RVA: 0x00030A42 File Offset: 0x0002EC42
		public int button { get; protected set; }

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000B29 RID: 2857 RVA: 0x00030A4B File Offset: 0x0002EC4B
		// (set) Token: 0x06000B2A RID: 2858 RVA: 0x00030A53 File Offset: 0x0002EC53
		public int pressedButtons { get; protected set; }

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000B2B RID: 2859 RVA: 0x00030A5C File Offset: 0x0002EC5C
		public bool shiftKey
		{
			get
			{
				return (this.modifiers & EventModifiers.Shift) > EventModifiers.None;
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000B2C RID: 2860 RVA: 0x00030A7C File Offset: 0x0002EC7C
		public bool ctrlKey
		{
			get
			{
				return (this.modifiers & EventModifiers.Control) > EventModifiers.None;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000B2D RID: 2861 RVA: 0x00030A9C File Offset: 0x0002EC9C
		public bool commandKey
		{
			get
			{
				return (this.modifiers & EventModifiers.Command) > EventModifiers.None;
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000B2E RID: 2862 RVA: 0x00030ABC File Offset: 0x0002ECBC
		public bool altKey
		{
			get
			{
				return (this.modifiers & EventModifiers.Alt) > EventModifiers.None;
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000B2F RID: 2863 RVA: 0x00030AD9 File Offset: 0x0002ECD9
		// (set) Token: 0x06000B30 RID: 2864 RVA: 0x00030AE1 File Offset: 0x0002ECE1
		bool IMouseEventInternal.triggeredByOS { get; set; }

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000B31 RID: 2865 RVA: 0x00030AEA File Offset: 0x0002ECEA
		// (set) Token: 0x06000B32 RID: 2866 RVA: 0x00030AF2 File Offset: 0x0002ECF2
		bool IMouseEventInternal.recomputeTopElementUnderMouse { get; set; }

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000B33 RID: 2867 RVA: 0x00030AFB File Offset: 0x0002ECFB
		// (set) Token: 0x06000B34 RID: 2868 RVA: 0x00030B03 File Offset: 0x0002ED03
		IPointerEvent IMouseEventInternal.sourcePointerEvent { get; set; }

		// Token: 0x06000B35 RID: 2869 RVA: 0x00030B0C File Offset: 0x0002ED0C
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x00030B20 File Offset: 0x0002ED20
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown | EventBase.EventPropagation.Cancellable;
			this.modifiers = EventModifiers.None;
			this.mousePosition = Vector2.zero;
			this.localMousePosition = Vector2.zero;
			this.mouseDelta = Vector2.zero;
			this.clickCount = 0;
			this.button = 0;
			this.pressedButtons = 0;
			((IMouseEventInternal)this).triggeredByOS = false;
			((IMouseEventInternal)this).recomputeTopElementUnderMouse = true;
			((IMouseEventInternal)this).sourcePointerEvent = null;
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000B37 RID: 2871 RVA: 0x00030B94 File Offset: 0x0002ED94
		// (set) Token: 0x06000B38 RID: 2872 RVA: 0x00030BAC File Offset: 0x0002EDAC
		public override IEventHandler currentTarget
		{
			get
			{
				return base.currentTarget;
			}
			internal set
			{
				base.currentTarget = value;
				VisualElement visualElement = this.currentTarget as VisualElement;
				bool flag = visualElement != null;
				if (flag)
				{
					this.localMousePosition = visualElement.WorldToLocal(this.mousePosition);
				}
				else
				{
					this.localMousePosition = this.mousePosition;
				}
			}
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x00030BFC File Offset: 0x0002EDFC
		protected internal override void PreDispatch(IPanel panel)
		{
			base.PreDispatch(panel);
			bool triggeredByOS = ((IMouseEventInternal)this).triggeredByOS;
			if (triggeredByOS)
			{
				PointerDeviceState.SavePointerPosition(PointerId.mousePointerId, this.mousePosition, panel, panel.contextType);
			}
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x00030C38 File Offset: 0x0002EE38
		protected internal override void PostDispatch(IPanel panel)
		{
			EventBase eventBase = ((IMouseEventInternal)this).sourcePointerEvent as EventBase;
			bool flag = eventBase != null;
			if (flag)
			{
				Debug.Assert(eventBase.processed);
				BaseVisualElementPanel baseVisualElementPanel = panel as BaseVisualElementPanel;
				if (baseVisualElementPanel != null)
				{
					baseVisualElementPanel.CommitElementUnderPointers();
				}
				bool isPropagationStopped = base.isPropagationStopped;
				if (isPropagationStopped)
				{
					eventBase.StopPropagation();
				}
				bool isImmediatePropagationStopped = base.isImmediatePropagationStopped;
				if (isImmediatePropagationStopped)
				{
					eventBase.StopImmediatePropagation();
				}
				bool isDefaultPrevented = base.isDefaultPrevented;
				if (isDefaultPrevented)
				{
					eventBase.PreventDefault();
				}
				eventBase.processedByFocusController |= base.processedByFocusController;
			}
			base.PostDispatch(panel);
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x00030CD4 File Offset: 0x0002EED4
		public static T GetPooled(Event systemEvent)
		{
			T pooled = EventBase<T>.GetPooled();
			pooled.imguiEvent = systemEvent;
			bool flag = systemEvent != null;
			if (flag)
			{
				pooled.modifiers = systemEvent.modifiers;
				pooled.mousePosition = systemEvent.mousePosition;
				pooled.localMousePosition = systemEvent.mousePosition;
				pooled.mouseDelta = systemEvent.delta;
				pooled.button = systemEvent.button;
				pooled.pressedButtons = PointerDeviceState.GetPressedButtons(PointerId.mousePointerId);
				pooled.clickCount = systemEvent.clickCount;
				pooled.triggeredByOS = true;
				pooled.recomputeTopElementUnderMouse = true;
			}
			return pooled;
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x00030DA4 File Offset: 0x0002EFA4
		internal static T GetPooled(IMouseEvent triggerEvent, Vector2 mousePosition, bool recomputeTopElementUnderMouse)
		{
			bool flag = triggerEvent != null;
			T t;
			if (flag)
			{
				t = MouseEventBase<T>.GetPooled(triggerEvent);
			}
			else
			{
				T pooled = EventBase<T>.GetPooled();
				pooled.mousePosition = mousePosition;
				pooled.localMousePosition = mousePosition;
				pooled.recomputeTopElementUnderMouse = recomputeTopElementUnderMouse;
				t = pooled;
			}
			return t;
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x00030DF8 File Offset: 0x0002EFF8
		public static T GetPooled(IMouseEvent triggerEvent)
		{
			T pooled = EventBase<T>.GetPooled(triggerEvent as EventBase);
			bool flag = triggerEvent != null;
			if (flag)
			{
				pooled.modifiers = triggerEvent.modifiers;
				pooled.mousePosition = triggerEvent.mousePosition;
				pooled.localMousePosition = triggerEvent.mousePosition;
				pooled.mouseDelta = triggerEvent.mouseDelta;
				pooled.button = triggerEvent.button;
				pooled.pressedButtons = triggerEvent.pressedButtons;
				pooled.clickCount = triggerEvent.clickCount;
				IMouseEventInternal mouseEventInternal = triggerEvent as IMouseEventInternal;
				bool flag2 = mouseEventInternal != null;
				if (flag2)
				{
					pooled.triggeredByOS = mouseEventInternal.triggeredByOS;
					pooled.recomputeTopElementUnderMouse = false;
				}
			}
			return pooled;
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x00030ED4 File Offset: 0x0002F0D4
		protected static T GetPooled(IPointerEvent pointerEvent)
		{
			T pooled = EventBase<T>.GetPooled();
			EventBase eventBase = pooled;
			EventBase eventBase2 = pointerEvent as EventBase;
			eventBase.target = ((eventBase2 != null) ? eventBase2.target : null);
			EventBase eventBase3 = pooled;
			EventBase eventBase4 = pointerEvent as EventBase;
			eventBase3.imguiEvent = ((eventBase4 != null) ? eventBase4.imguiEvent : null);
			pooled.modifiers = pointerEvent.modifiers;
			pooled.mousePosition = pointerEvent.position;
			pooled.localMousePosition = pointerEvent.position;
			pooled.mouseDelta = pointerEvent.deltaPosition;
			pooled.button = ((pointerEvent.button == -1) ? 0 : pointerEvent.button);
			pooled.pressedButtons = pointerEvent.pressedButtons;
			pooled.clickCount = pointerEvent.clickCount;
			IPointerEventInternal pointerEventInternal = pointerEvent as IPointerEventInternal;
			bool flag = pointerEventInternal != null;
			if (flag)
			{
				pooled.triggeredByOS = pointerEventInternal.triggeredByOS;
				pooled.recomputeTopElementUnderMouse = true;
				pooled.sourcePointerEvent = pointerEvent;
			}
			return pooled;
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x00030FFF File Offset: 0x0002F1FF
		protected MouseEventBase()
		{
			this.LocalInit();
		}
	}
}
