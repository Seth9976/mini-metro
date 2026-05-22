using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements
{
	// Token: 0x0200017D RID: 381
	public abstract class EventBase : IDisposable
	{
		// Token: 0x060009F2 RID: 2546 RVA: 0x0002DD64 File Offset: 0x0002BF64
		protected static long RegisterEventType()
		{
			return EventBase.s_LastTypeId += 1L;
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060009F3 RID: 2547 RVA: 0x0002DD84 File Offset: 0x0002BF84
		public virtual long eventTypeId
		{
			get
			{
				return -1L;
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060009F4 RID: 2548 RVA: 0x0002DD88 File Offset: 0x0002BF88
		internal EventCategory eventCategory { get; }

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060009F5 RID: 2549 RVA: 0x0002DD90 File Offset: 0x0002BF90
		// (set) Token: 0x060009F6 RID: 2550 RVA: 0x0002DD98 File Offset: 0x0002BF98
		public long timestamp { get; private set; }

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060009F7 RID: 2551 RVA: 0x0002DDA1 File Offset: 0x0002BFA1
		// (set) Token: 0x060009F8 RID: 2552 RVA: 0x0002DDA9 File Offset: 0x0002BFA9
		internal ulong eventId { get; private set; }

		// Token: 0x170001F6 RID: 502
		// (set) Token: 0x060009F9 RID: 2553 RVA: 0x0002DDB2 File Offset: 0x0002BFB2
		private ulong triggerEventId
		{
			[CompilerGenerated]
			set
			{
				this.<triggerEventId>k__BackingField = value;
			}
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x0002DDBB File Offset: 0x0002BFBB
		internal void SetTriggerEventId(ulong id)
		{
			this.triggerEventId = id;
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060009FB RID: 2555 RVA: 0x0002DDC6 File Offset: 0x0002BFC6
		// (set) Token: 0x060009FC RID: 2556 RVA: 0x0002DDCE File Offset: 0x0002BFCE
		internal EventBase.EventPropagation propagation { get; set; }

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060009FD RID: 2557 RVA: 0x0002DDD7 File Offset: 0x0002BFD7
		// (set) Token: 0x060009FE RID: 2558 RVA: 0x0002DDDF File Offset: 0x0002BFDF
		internal PropagationPaths path { get; set; }

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060009FF RID: 2559 RVA: 0x0002DDE8 File Offset: 0x0002BFE8
		// (set) Token: 0x06000A00 RID: 2560 RVA: 0x0002DDF0 File Offset: 0x0002BFF0
		private EventBase.LifeCycleStatus lifeCycleStatus { get; set; }

		// Token: 0x06000A01 RID: 2561 RVA: 0x00002F4A File Offset: 0x0000114A
		[Obsolete("Override PreDispatch(IPanel panel) instead.")]
		protected virtual void PreDispatch()
		{
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x0002DDF9 File Offset: 0x0002BFF9
		protected internal virtual void PreDispatch(IPanel panel)
		{
			this.PreDispatch();
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x00002F4A File Offset: 0x0000114A
		[Obsolete("Override PostDispatch(IPanel panel) instead.")]
		protected virtual void PostDispatch()
		{
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x0002DE03 File Offset: 0x0002C003
		protected internal virtual void PostDispatch(IPanel panel)
		{
			this.PostDispatch();
			this.processed = true;
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000A05 RID: 2565 RVA: 0x0002DE18 File Offset: 0x0002C018
		public bool bubbles
		{
			get
			{
				return (this.propagation & EventBase.EventPropagation.Bubbles) > EventBase.EventPropagation.None;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000A06 RID: 2566 RVA: 0x0002DE38 File Offset: 0x0002C038
		public bool tricklesDown
		{
			get
			{
				return (this.propagation & EventBase.EventPropagation.TricklesDown) > EventBase.EventPropagation.None;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000A07 RID: 2567 RVA: 0x0002DE55 File Offset: 0x0002C055
		internal bool bubblesOrTricklesDown
		{
			get
			{
				return (this.propagation & (EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown)) > EventBase.EventPropagation.None;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000A08 RID: 2568 RVA: 0x0002DE64 File Offset: 0x0002C064
		// (set) Token: 0x06000A09 RID: 2569 RVA: 0x0002DE84 File Offset: 0x0002C084
		internal bool skipDisabledElements
		{
			get
			{
				return (this.propagation & EventBase.EventPropagation.SkipDisabledElements) > EventBase.EventPropagation.None;
			}
			set
			{
				if (value)
				{
					this.propagation |= EventBase.EventPropagation.SkipDisabledElements;
				}
				else
				{
					this.propagation &= ~EventBase.EventPropagation.SkipDisabledElements;
				}
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000A0A RID: 2570 RVA: 0x0002DEBC File Offset: 0x0002C0BC
		// (set) Token: 0x06000A0B RID: 2571 RVA: 0x0002DEDC File Offset: 0x0002C0DC
		internal bool ignoreCompositeRoots
		{
			get
			{
				return (this.propagation & EventBase.EventPropagation.IgnoreCompositeRoots) > EventBase.EventPropagation.None;
			}
			set
			{
				if (value)
				{
					this.propagation |= EventBase.EventPropagation.IgnoreCompositeRoots;
				}
				else
				{
					this.propagation &= ~EventBase.EventPropagation.IgnoreCompositeRoots;
				}
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000A0C RID: 2572 RVA: 0x0002DF15 File Offset: 0x0002C115
		// (set) Token: 0x06000A0D RID: 2573 RVA: 0x0002DF1D File Offset: 0x0002C11D
		internal IEventHandler leafTarget { get; private set; }

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000A0E RID: 2574 RVA: 0x0002DF28 File Offset: 0x0002C128
		// (set) Token: 0x06000A0F RID: 2575 RVA: 0x0002DF40 File Offset: 0x0002C140
		public IEventHandler target
		{
			get
			{
				return this.m_Target;
			}
			set
			{
				this.m_Target = value;
				bool flag = this.leafTarget == null;
				if (flag)
				{
					this.leafTarget = value;
				}
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000A10 RID: 2576 RVA: 0x0002DF6C File Offset: 0x0002C16C
		internal List<IEventHandler> skipElements { get; } = new List<IEventHandler>();

		// Token: 0x06000A11 RID: 2577 RVA: 0x0002DF74 File Offset: 0x0002C174
		internal bool Skip(IEventHandler h)
		{
			return this.skipElements.Contains(h);
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000A12 RID: 2578 RVA: 0x0002DF94 File Offset: 0x0002C194
		// (set) Token: 0x06000A13 RID: 2579 RVA: 0x0002DFB4 File Offset: 0x0002C1B4
		public bool isPropagationStopped
		{
			get
			{
				return (this.lifeCycleStatus & EventBase.LifeCycleStatus.PropagationStopped) > EventBase.LifeCycleStatus.None;
			}
			private set
			{
				if (value)
				{
					this.lifeCycleStatus |= EventBase.LifeCycleStatus.PropagationStopped;
				}
				else
				{
					this.lifeCycleStatus &= ~EventBase.LifeCycleStatus.PropagationStopped;
				}
			}
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x0002DFEC File Offset: 0x0002C1EC
		public void StopPropagation()
		{
			this.isPropagationStopped = true;
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000A15 RID: 2581 RVA: 0x0002DFF8 File Offset: 0x0002C1F8
		// (set) Token: 0x06000A16 RID: 2582 RVA: 0x0002E018 File Offset: 0x0002C218
		public bool isImmediatePropagationStopped
		{
			get
			{
				return (this.lifeCycleStatus & EventBase.LifeCycleStatus.ImmediatePropagationStopped) > EventBase.LifeCycleStatus.None;
			}
			private set
			{
				if (value)
				{
					this.lifeCycleStatus |= EventBase.LifeCycleStatus.ImmediatePropagationStopped;
				}
				else
				{
					this.lifeCycleStatus &= ~EventBase.LifeCycleStatus.ImmediatePropagationStopped;
				}
			}
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x0002E050 File Offset: 0x0002C250
		public void StopImmediatePropagation()
		{
			this.isPropagationStopped = true;
			this.isImmediatePropagationStopped = true;
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000A18 RID: 2584 RVA: 0x0002E064 File Offset: 0x0002C264
		// (set) Token: 0x06000A19 RID: 2585 RVA: 0x0002E084 File Offset: 0x0002C284
		public bool isDefaultPrevented
		{
			get
			{
				return (this.lifeCycleStatus & EventBase.LifeCycleStatus.DefaultPrevented) > EventBase.LifeCycleStatus.None;
			}
			private set
			{
				if (value)
				{
					this.lifeCycleStatus |= EventBase.LifeCycleStatus.DefaultPrevented;
				}
				else
				{
					this.lifeCycleStatus &= ~EventBase.LifeCycleStatus.DefaultPrevented;
				}
			}
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x0002E0BC File Offset: 0x0002C2BC
		public void PreventDefault()
		{
			bool flag = (this.propagation & EventBase.EventPropagation.Cancellable) == EventBase.EventPropagation.Cancellable;
			if (flag)
			{
				this.isDefaultPrevented = true;
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000A1B RID: 2587 RVA: 0x0002E0E3 File Offset: 0x0002C2E3
		// (set) Token: 0x06000A1C RID: 2588 RVA: 0x0002E0EB File Offset: 0x0002C2EB
		public PropagationPhase propagationPhase { get; internal set; }

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x0002E0F4 File Offset: 0x0002C2F4
		// (set) Token: 0x06000A1E RID: 2590 RVA: 0x0002E10C File Offset: 0x0002C30C
		public virtual IEventHandler currentTarget
		{
			get
			{
				return this.m_CurrentTarget;
			}
			internal set
			{
				this.m_CurrentTarget = value;
				bool flag = this.imguiEvent != null;
				if (flag)
				{
					VisualElement visualElement = this.currentTarget as VisualElement;
					bool flag2 = visualElement != null;
					if (flag2)
					{
						this.imguiEvent.mousePosition = visualElement.WorldToLocal(this.originalMousePosition);
					}
					else
					{
						this.imguiEvent.mousePosition = this.originalMousePosition;
					}
				}
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000A1F RID: 2591 RVA: 0x0002E174 File Offset: 0x0002C374
		// (set) Token: 0x06000A20 RID: 2592 RVA: 0x0002E194 File Offset: 0x0002C394
		public bool dispatch
		{
			get
			{
				return (this.lifeCycleStatus & EventBase.LifeCycleStatus.Dispatching) > EventBase.LifeCycleStatus.None;
			}
			internal set
			{
				if (value)
				{
					this.lifeCycleStatus |= EventBase.LifeCycleStatus.Dispatching;
					this.dispatched = true;
				}
				else
				{
					this.lifeCycleStatus &= ~EventBase.LifeCycleStatus.Dispatching;
				}
			}
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x0002E1D4 File Offset: 0x0002C3D4
		internal void MarkReceivedByDispatcher()
		{
			Debug.Assert(!this.dispatched, "Events cannot be dispatched more than once.");
			this.dispatched = true;
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000A22 RID: 2594 RVA: 0x0002E1F4 File Offset: 0x0002C3F4
		// (set) Token: 0x06000A23 RID: 2595 RVA: 0x0002E218 File Offset: 0x0002C418
		private bool dispatched
		{
			get
			{
				return (this.lifeCycleStatus & EventBase.LifeCycleStatus.Dispatched) > EventBase.LifeCycleStatus.None;
			}
			set
			{
				if (value)
				{
					this.lifeCycleStatus |= EventBase.LifeCycleStatus.Dispatched;
				}
				else
				{
					this.lifeCycleStatus &= ~EventBase.LifeCycleStatus.Dispatched;
				}
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000A24 RID: 2596 RVA: 0x0002E258 File Offset: 0x0002C458
		// (set) Token: 0x06000A25 RID: 2597 RVA: 0x0002E27C File Offset: 0x0002C47C
		internal bool processed
		{
			get
			{
				return (this.lifeCycleStatus & EventBase.LifeCycleStatus.Processed) > EventBase.LifeCycleStatus.None;
			}
			private set
			{
				if (value)
				{
					this.lifeCycleStatus |= EventBase.LifeCycleStatus.Processed;
				}
				else
				{
					this.lifeCycleStatus &= ~EventBase.LifeCycleStatus.Processed;
				}
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000A26 RID: 2598 RVA: 0x0002E2BC File Offset: 0x0002C4BC
		// (set) Token: 0x06000A27 RID: 2599 RVA: 0x0002E2E0 File Offset: 0x0002C4E0
		internal bool processedByFocusController
		{
			get
			{
				return (this.lifeCycleStatus & EventBase.LifeCycleStatus.ProcessedByFocusController) > EventBase.LifeCycleStatus.None;
			}
			set
			{
				if (value)
				{
					this.lifeCycleStatus |= EventBase.LifeCycleStatus.ProcessedByFocusController;
				}
				else
				{
					this.lifeCycleStatus &= ~EventBase.LifeCycleStatus.ProcessedByFocusController;
				}
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000A28 RID: 2600 RVA: 0x0002E320 File Offset: 0x0002C520
		// (set) Token: 0x06000A29 RID: 2601 RVA: 0x0002E340 File Offset: 0x0002C540
		internal bool stopDispatch
		{
			get
			{
				return (this.lifeCycleStatus & EventBase.LifeCycleStatus.StopDispatch) > EventBase.LifeCycleStatus.None;
			}
			set
			{
				if (value)
				{
					this.lifeCycleStatus |= EventBase.LifeCycleStatus.StopDispatch;
				}
				else
				{
					this.lifeCycleStatus &= ~EventBase.LifeCycleStatus.StopDispatch;
				}
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000A2A RID: 2602 RVA: 0x0002E37C File Offset: 0x0002C57C
		// (set) Token: 0x06000A2B RID: 2603 RVA: 0x0002E3A0 File Offset: 0x0002C5A0
		internal bool propagateToIMGUI
		{
			get
			{
				return (this.lifeCycleStatus & EventBase.LifeCycleStatus.PropagateToIMGUI) > EventBase.LifeCycleStatus.None;
			}
			set
			{
				if (value)
				{
					this.lifeCycleStatus |= EventBase.LifeCycleStatus.PropagateToIMGUI;
				}
				else
				{
					this.lifeCycleStatus &= ~EventBase.LifeCycleStatus.PropagateToIMGUI;
				}
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000A2C RID: 2604 RVA: 0x0002E3E0 File Offset: 0x0002C5E0
		// (set) Token: 0x06000A2D RID: 2605 RVA: 0x0002E400 File Offset: 0x0002C600
		private bool imguiEventIsValid
		{
			get
			{
				return (this.lifeCycleStatus & EventBase.LifeCycleStatus.IMGUIEventIsValid) > EventBase.LifeCycleStatus.None;
			}
			set
			{
				if (value)
				{
					this.lifeCycleStatus |= EventBase.LifeCycleStatus.IMGUIEventIsValid;
				}
				else
				{
					this.lifeCycleStatus &= ~EventBase.LifeCycleStatus.IMGUIEventIsValid;
				}
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000A2E RID: 2606 RVA: 0x0002E43C File Offset: 0x0002C63C
		// (set) Token: 0x06000A2F RID: 2607 RVA: 0x0002E460 File Offset: 0x0002C660
		public Event imguiEvent
		{
			get
			{
				return this.imguiEventIsValid ? this.m_ImguiEvent : null;
			}
			protected set
			{
				bool flag = this.m_ImguiEvent == null;
				if (flag)
				{
					this.m_ImguiEvent = new Event();
				}
				bool flag2 = value != null;
				if (flag2)
				{
					this.m_ImguiEvent.CopyFrom(value);
					this.imguiEventIsValid = true;
					this.originalMousePosition = value.mousePosition;
				}
				else
				{
					this.imguiEventIsValid = false;
				}
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000A30 RID: 2608 RVA: 0x0002E4C0 File Offset: 0x0002C6C0
		// (set) Token: 0x06000A31 RID: 2609 RVA: 0x0002E4C8 File Offset: 0x0002C6C8
		public Vector2 originalMousePosition { get; private set; }

		// Token: 0x06000A32 RID: 2610 RVA: 0x0002E4D1 File Offset: 0x0002C6D1
		protected virtual void Init()
		{
			this.LocalInit();
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x0002E4DC File Offset: 0x0002C6DC
		private void LocalInit()
		{
			this.timestamp = Panel.TimeSinceStartupMs();
			this.triggerEventId = 0UL;
			ulong num = EventBase.s_NextEventId;
			EventBase.s_NextEventId = num + 1UL;
			this.eventId = num;
			this.propagation = EventBase.EventPropagation.None;
			PropagationPaths path = this.path;
			if (path != null)
			{
				path.Release();
			}
			this.path = null;
			this.leafTarget = null;
			this.target = null;
			this.skipElements.Clear();
			this.isPropagationStopped = false;
			this.isImmediatePropagationStopped = false;
			this.isDefaultPrevented = false;
			this.propagationPhase = PropagationPhase.None;
			this.originalMousePosition = Vector2.zero;
			this.m_CurrentTarget = null;
			this.dispatch = false;
			this.stopDispatch = false;
			this.propagateToIMGUI = true;
			this.dispatched = false;
			this.processed = false;
			this.processedByFocusController = false;
			this.imguiEventIsValid = false;
			this.pooled = false;
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x0002E5C5 File Offset: 0x0002C7C5
		protected EventBase()
			: this(EventCategory.Default)
		{
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x0002E5D0 File Offset: 0x0002C7D0
		internal EventBase(EventCategory category)
		{
			this.eventCategory = category;
			this.m_ImguiEvent = null;
			this.LocalInit();
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000A36 RID: 2614 RVA: 0x0002E5FC File Offset: 0x0002C7FC
		// (set) Token: 0x06000A37 RID: 2615 RVA: 0x0002E61C File Offset: 0x0002C81C
		protected bool pooled
		{
			get
			{
				return (this.lifeCycleStatus & EventBase.LifeCycleStatus.Pooled) > EventBase.LifeCycleStatus.None;
			}
			set
			{
				if (value)
				{
					this.lifeCycleStatus |= EventBase.LifeCycleStatus.Pooled;
				}
				else
				{
					this.lifeCycleStatus &= ~EventBase.LifeCycleStatus.Pooled;
				}
			}
		}

		// Token: 0x06000A38 RID: 2616
		internal abstract void Acquire();

		// Token: 0x06000A39 RID: 2617
		public abstract void Dispose();

		// Token: 0x04000589 RID: 1417
		private static long s_LastTypeId;

		// Token: 0x0400058B RID: 1419
		private static ulong s_NextEventId;

		// Token: 0x04000593 RID: 1427
		private IEventHandler m_Target;

		// Token: 0x04000596 RID: 1430
		private IEventHandler m_CurrentTarget;

		// Token: 0x04000597 RID: 1431
		private Event m_ImguiEvent;

		// Token: 0x0200017E RID: 382
		[Flags]
		internal enum EventPropagation
		{
			// Token: 0x0400059A RID: 1434
			None = 0,
			// Token: 0x0400059B RID: 1435
			Bubbles = 1,
			// Token: 0x0400059C RID: 1436
			TricklesDown = 2,
			// Token: 0x0400059D RID: 1437
			Cancellable = 4,
			// Token: 0x0400059E RID: 1438
			SkipDisabledElements = 8,
			// Token: 0x0400059F RID: 1439
			IgnoreCompositeRoots = 16
		}

		// Token: 0x0200017F RID: 383
		[Flags]
		private enum LifeCycleStatus
		{
			// Token: 0x040005A1 RID: 1441
			None = 0,
			// Token: 0x040005A2 RID: 1442
			PropagationStopped = 1,
			// Token: 0x040005A3 RID: 1443
			ImmediatePropagationStopped = 2,
			// Token: 0x040005A4 RID: 1444
			DefaultPrevented = 4,
			// Token: 0x040005A5 RID: 1445
			Dispatching = 8,
			// Token: 0x040005A6 RID: 1446
			Pooled = 16,
			// Token: 0x040005A7 RID: 1447
			IMGUIEventIsValid = 32,
			// Token: 0x040005A8 RID: 1448
			StopDispatch = 64,
			// Token: 0x040005A9 RID: 1449
			PropagateToIMGUI = 128,
			// Token: 0x040005AA RID: 1450
			Dispatched = 512,
			// Token: 0x040005AB RID: 1451
			Processed = 1024,
			// Token: 0x040005AC RID: 1452
			ProcessedByFocusController = 2048
		}
	}
}
