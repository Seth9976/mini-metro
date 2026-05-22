using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using JetBrains.Annotations;

namespace UnityEngine.UIElements
{
	// Token: 0x02000163 RID: 355
	public sealed class EventDispatcher
	{
		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000997 RID: 2455 RVA: 0x0002CA30 File Offset: 0x0002AC30
		internal PointerDispatchState pointerState { get; } = new PointerDispatchState();

		// Token: 0x06000998 RID: 2456 RVA: 0x0002CA38 File Offset: 0x0002AC38
		internal static EventDispatcher CreateForRuntime(IList<IEventDispatchingStrategy> strategies)
		{
			return new EventDispatcher(strategies);
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x0002CA50 File Offset: 0x0002AC50
		[Obsolete("Please use EventDispatcher.CreateDefault().")]
		internal EventDispatcher()
			: this(EventDispatcher.s_EditorStrategies)
		{
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x0002CA60 File Offset: 0x0002AC60
		private EventDispatcher(IList<IEventDispatchingStrategy> strategies)
		{
			this.m_DispatchingStrategies = new List<IEventDispatchingStrategy>();
			this.m_DispatchingStrategies.AddRange(strategies);
			this.m_Queue = EventDispatcher.k_EventQueuePool.Get();
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x0600099B RID: 2459 RVA: 0x0002CAD4 File Offset: 0x0002ACD4
		private bool dispatchImmediately
		{
			get
			{
				return this.m_Immediate || this.m_GateCount == 0U;
			}
		}

		// Token: 0x170001EB RID: 491
		// (set) Token: 0x0600099C RID: 2460 RVA: 0x0002CAFA File Offset: 0x0002ACFA
		private bool processingEvents
		{
			[CompilerGenerated]
			set
			{
				this.<processingEvents>k__BackingField = value;
			}
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x0002CB04 File Offset: 0x0002AD04
		internal void Dispatch(EventBase evt, [NotNull] IPanel panel, DispatchMode dispatchMode)
		{
			evt.MarkReceivedByDispatcher();
			bool flag = evt.eventTypeId == EventBase<IMGUIEvent>.TypeId();
			if (flag)
			{
				Event imguiEvent = evt.imguiEvent;
				bool flag2 = imguiEvent.rawType == EventType.Repaint;
				if (flag2)
				{
					return;
				}
			}
			bool flag3 = this.dispatchImmediately || dispatchMode == DispatchMode.Immediate;
			if (flag3)
			{
				this.ProcessEvent(evt, panel);
			}
			else
			{
				bool flag4 = this.HandleRecursiveState(evt);
				if (!flag4)
				{
					evt.Acquire();
					this.m_Queue.Enqueue(new EventDispatcher.EventRecord
					{
						m_Event = evt,
						m_Panel = panel
					});
				}
			}
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x0002CBA4 File Offset: 0x0002ADA4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private bool HandleRecursiveState(EventBase evt)
		{
			bool flag = this.m_GateDepth <= 400U;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = this.m_DispatchStackFrame != 0;
				if (flag3)
				{
					StackTrace stackTrace = new StackTrace(1, true);
					StringBuilder stringBuilder = new StringBuilder();
					int num = stackTrace.FrameCount - this.m_DispatchStackFrame;
					stringBuilder.AppendLine(string.Format("Recursively dispatching event {0} from another event {1} (depth = {2})", evt, this.m_CurrentEvent, this.m_GateDepth));
					for (int i = 0; i < num; i++)
					{
						StackFrame frame = stackTrace.GetFrame(i);
						stringBuilder.Append(frame.GetMethod()).AppendFormat("({0}:{1}", frame.GetFileName(), frame.GetFileLineNumber()).AppendLine(")");
					}
					Debug.LogFormat(LogType.Error, LogOption.NoStacktrace, null, stringBuilder.ToString(), Array.Empty<object>());
				}
				else
				{
					Debug.LogFormat(LogType.Error, LogOption.NoStacktrace, null, string.Format("Recursively dispatching event {0} from another event {1} (depth = {2})", evt, this.m_CurrentEvent, this.m_GateDepth), Array.Empty<object>());
				}
				bool flag4 = this.m_GateDepth > 500U;
				if (flag4)
				{
					Debug.LogErrorFormat("Ignoring event {0}: too many events dispatched recurively", new object[] { evt });
					flag2 = true;
				}
				else
				{
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x0002CCEF File Offset: 0x0002AEEF
		internal void CloseGate()
		{
			this.m_GateCount += 1U;
			this.m_GateDepth += 1U;
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x0002CD10 File Offset: 0x0002AF10
		internal void OpenGate()
		{
			Debug.Assert(this.m_GateCount > 0U);
			bool flag = this.m_GateCount > 0U;
			if (flag)
			{
				this.m_GateCount -= 1U;
			}
			try
			{
				bool flag2 = this.m_GateCount == 0U;
				if (flag2)
				{
					this.ProcessEventQueue();
				}
			}
			finally
			{
				Debug.Assert(this.m_GateDepth > 0U, "m_GateDepth > 0");
				bool flag3 = this.m_GateDepth > 0U;
				if (flag3)
				{
					this.m_GateDepth -= 1U;
				}
			}
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x0002CDAC File Offset: 0x0002AFAC
		private void ProcessEventQueue()
		{
			Queue<EventDispatcher.EventRecord> queue = this.m_Queue;
			this.m_Queue = EventDispatcher.k_EventQueuePool.Get();
			ExitGUIException ex = null;
			try
			{
				this.processingEvents = true;
				while (queue.Count > 0)
				{
					EventDispatcher.EventRecord eventRecord = queue.Dequeue();
					EventBase @event = eventRecord.m_Event;
					IPanel panel = eventRecord.m_Panel;
					try
					{
						this.ProcessEvent(@event, panel);
					}
					catch (ExitGUIException ex2)
					{
						Debug.Assert(ex == null);
						ex = ex2;
					}
					finally
					{
						@event.Dispose();
					}
				}
			}
			finally
			{
				this.processingEvents = false;
				EventDispatcher.k_EventQueuePool.Release(queue);
			}
			bool flag = ex != null;
			if (flag)
			{
				throw ex;
			}
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x0002CE84 File Offset: 0x0002B084
		private void ProcessEvent(EventBase evt, [NotNull] IPanel panel)
		{
			Event imguiEvent = evt.imguiEvent;
			bool flag = imguiEvent != null && imguiEvent.rawType == EventType.Used;
			using (new EventDispatcherGate(this))
			{
				evt.PreDispatch(panel);
				try
				{
					this.m_CurrentEvent = evt;
					this.m_DispatchStackFrame = ((this.m_GateDepth > 490U) ? new StackTrace().FrameCount : 0);
					bool flag2 = !evt.stopDispatch && !evt.isPropagationStopped;
					if (flag2)
					{
						this.ApplyDispatchingStrategies(evt, panel, flag);
					}
					PropagationPaths propagationPaths = evt.path;
					VisualElement visualElement;
					bool flag3;
					if (propagationPaths == null && evt.bubblesOrTricklesDown)
					{
						visualElement = evt.leafTarget as VisualElement;
						flag3 = visualElement != null;
					}
					else
					{
						flag3 = false;
					}
					bool flag4 = flag3;
					if (flag4)
					{
						propagationPaths = PropagationPaths.Build(visualElement, evt);
						evt.path = propagationPaths;
						EventDebugger.LogPropagationPaths(evt, propagationPaths);
					}
					bool flag5 = propagationPaths != null;
					if (flag5)
					{
						foreach (VisualElement visualElement2 in propagationPaths.targetElements)
						{
							bool flag6 = visualElement2.panel == panel;
							if (flag6)
							{
								evt.target = visualElement2;
								EventDispatchUtilities.ExecuteDefaultAction(evt);
							}
						}
						evt.target = evt.leafTarget;
					}
					else
					{
						VisualElement visualElement3 = evt.target as VisualElement;
						bool flag7 = visualElement3 == null;
						if (flag7)
						{
							visualElement3 = (evt.target = panel.visualTree);
						}
						bool flag8 = visualElement3.panel == panel;
						if (flag8)
						{
							EventDispatchUtilities.ExecuteDefaultAction(evt);
						}
					}
				}
				finally
				{
					this.m_CurrentEvent = null;
				}
				evt.PostDispatch(panel);
				this.m_ClickDetector.ProcessEvent(evt);
				Debug.Assert(flag || evt.isPropagationStopped || imguiEvent == null || imguiEvent.rawType != EventType.Used, "Event is used but not stopped.");
			}
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x0002D0B4 File Offset: 0x0002B2B4
		private void ApplyDispatchingStrategies(EventBase evt, IPanel panel, bool imguiEventIsInitiallyUsed)
		{
			foreach (IEventDispatchingStrategy eventDispatchingStrategy in this.m_DispatchingStrategies)
			{
				bool flag = eventDispatchingStrategy.CanDispatchEvent(evt);
				if (flag)
				{
					eventDispatchingStrategy.DispatchEvent(evt, panel);
					Debug.Assert(imguiEventIsInitiallyUsed || evt.isPropagationStopped || evt.imguiEvent == null || evt.imguiEvent.rawType != EventType.Used, "Unexpected condition: !evt.isPropagationStopped && evt.imguiEvent.rawType == EventType.Used.");
					bool flag2 = evt.stopDispatch || evt.isPropagationStopped;
					if (flag2)
					{
						break;
					}
				}
			}
		}

		// Token: 0x04000562 RID: 1378
		internal ClickDetector m_ClickDetector = new ClickDetector();

		// Token: 0x04000563 RID: 1379
		private List<IEventDispatchingStrategy> m_DispatchingStrategies;

		// Token: 0x04000564 RID: 1380
		private static readonly ObjectPool<Queue<EventDispatcher.EventRecord>> k_EventQueuePool = new ObjectPool<Queue<EventDispatcher.EventRecord>>(() => new Queue<EventDispatcher.EventRecord>(), 100);

		// Token: 0x04000565 RID: 1381
		private Queue<EventDispatcher.EventRecord> m_Queue;

		// Token: 0x04000567 RID: 1383
		private uint m_GateCount;

		// Token: 0x04000568 RID: 1384
		private uint m_GateDepth = 0U;

		// Token: 0x04000569 RID: 1385
		internal const int k_MaxGateDepth = 500;

		// Token: 0x0400056A RID: 1386
		internal const int k_NumberOfEventsWithStackInfo = 10;

		// Token: 0x0400056B RID: 1387
		internal const int k_NumberOfEventsWithEventInfo = 100;

		// Token: 0x0400056C RID: 1388
		private int m_DispatchStackFrame = 0;

		// Token: 0x0400056D RID: 1389
		private EventBase m_CurrentEvent;

		// Token: 0x0400056E RID: 1390
		private Stack<EventDispatcher.DispatchContext> m_DispatchContexts = new Stack<EventDispatcher.DispatchContext>();

		// Token: 0x0400056F RID: 1391
		private static readonly IEventDispatchingStrategy[] s_EditorStrategies = new IEventDispatchingStrategy[]
		{
			new PointerCaptureDispatchingStrategy(),
			new MouseCaptureDispatchingStrategy(),
			new KeyboardEventDispatchingStrategy(),
			new PointerEventDispatchingStrategy(),
			new MouseEventDispatchingStrategy(),
			new NavigationEventDispatchingStrategy(),
			new CommandEventDispatchingStrategy(),
			new IMGUIEventDispatchingStrategy(),
			new DefaultDispatchingStrategy()
		};

		// Token: 0x04000570 RID: 1392
		private bool m_Immediate = false;

		// Token: 0x02000164 RID: 356
		private struct EventRecord
		{
			// Token: 0x04000572 RID: 1394
			public EventBase m_Event;

			// Token: 0x04000573 RID: 1395
			public IPanel m_Panel;
		}

		// Token: 0x02000165 RID: 357
		private struct DispatchContext
		{
			// Token: 0x04000574 RID: 1396
			public uint m_GateCount;

			// Token: 0x04000575 RID: 1397
			public Queue<EventDispatcher.EventRecord> m_Queue;
		}
	}
}
