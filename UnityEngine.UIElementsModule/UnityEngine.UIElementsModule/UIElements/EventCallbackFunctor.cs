using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000185 RID: 389
	internal class EventCallbackFunctor<TEventType> : EventCallbackFunctorBase where TEventType : EventBase<TEventType>, new()
	{
		// Token: 0x06000A52 RID: 2642 RVA: 0x0002E8A6 File Offset: 0x0002CAA6
		public EventCallbackFunctor(EventCallback<TEventType> callback, CallbackPhase phase, InvokePolicy invokePolicy = InvokePolicy.Default)
			: base(phase, invokePolicy)
		{
			this.m_Callback = callback;
			this.m_EventTypeId = EventBase<TEventType>.TypeId();
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x0002E8C4 File Offset: 0x0002CAC4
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
						this.m_Callback(evt as TEventType);
					}
				}
			}
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x0002E954 File Offset: 0x0002CB54
		public override bool IsEquivalentTo(long eventTypeId, Delegate callback, CallbackPhase phase)
		{
			return this.m_EventTypeId == eventTypeId && this.m_Callback == callback && base.phase == phase;
		}

		// Token: 0x040005B4 RID: 1460
		private readonly EventCallback<TEventType> m_Callback;

		// Token: 0x040005B5 RID: 1461
		private readonly long m_EventTypeId;
	}
}
