using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000186 RID: 390
	internal class EventCallbackFunctor<TEventType, TCallbackArgs> : EventCallbackFunctorBase where TEventType : EventBase<TEventType>, new()
	{
		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x0002E989 File Offset: 0x0002CB89
		// (set) Token: 0x06000A56 RID: 2646 RVA: 0x0002E991 File Offset: 0x0002CB91
		internal TCallbackArgs userArgs { get; set; }

		// Token: 0x06000A57 RID: 2647 RVA: 0x0002E99A File Offset: 0x0002CB9A
		public EventCallbackFunctor(EventCallback<TEventType, TCallbackArgs> callback, TCallbackArgs userArgs, CallbackPhase phase, InvokePolicy invokePolicy)
			: base(phase, invokePolicy)
		{
			this.userArgs = userArgs;
			this.m_Callback = callback;
			this.m_EventTypeId = EventBase<TEventType>.TypeId();
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x0002E9C4 File Offset: 0x0002CBC4
		public override void Invoke(EventBase evt, PropagationPhase propagationPhase)
		{
			bool flag = evt == null;
			if (flag)
			{
				throw new ArgumentNullException("evt");
			}
			bool flag2 = evt.eventTypeId != this.m_EventTypeId;
			if (!flag2)
			{
				bool flag3 = base.PhaseMatches(propagationPhase);
				if (flag3)
				{
					using (new EventDebuggerLogCall(this.m_Callback, evt))
					{
						this.m_Callback(evt as TEventType, this.userArgs);
					}
				}
			}
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x0002EA58 File Offset: 0x0002CC58
		public override bool IsEquivalentTo(long eventTypeId, Delegate callback, CallbackPhase phase)
		{
			return this.m_EventTypeId == eventTypeId && this.m_Callback == callback && base.phase == phase;
		}

		// Token: 0x040005B6 RID: 1462
		private readonly EventCallback<TEventType, TCallbackArgs> m_Callback;

		// Token: 0x040005B7 RID: 1463
		private readonly long m_EventTypeId;
	}
}
