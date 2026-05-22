using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000184 RID: 388
	internal abstract class EventCallbackFunctorBase
	{
		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x0002E823 File Offset: 0x0002CA23
		public CallbackPhase phase { get; }

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000A4D RID: 2637 RVA: 0x0002E82B File Offset: 0x0002CA2B
		public InvokePolicy invokePolicy { get; }

		// Token: 0x06000A4E RID: 2638 RVA: 0x0002E833 File Offset: 0x0002CA33
		protected EventCallbackFunctorBase(CallbackPhase phase, InvokePolicy invokePolicy)
		{
			this.phase = phase;
			this.invokePolicy = invokePolicy;
		}

		// Token: 0x06000A4F RID: 2639
		public abstract void Invoke(EventBase evt, PropagationPhase propagationPhase);

		// Token: 0x06000A50 RID: 2640
		public abstract bool IsEquivalentTo(long eventTypeId, Delegate callback, CallbackPhase phase);

		// Token: 0x06000A51 RID: 2641 RVA: 0x0002E84C File Offset: 0x0002CA4C
		protected bool PhaseMatches(PropagationPhase propagationPhase)
		{
			CallbackPhase phase = this.phase;
			CallbackPhase callbackPhase = phase;
			if (callbackPhase != CallbackPhase.TargetAndBubbleUp)
			{
				if (callbackPhase == CallbackPhase.TrickleDownAndTarget)
				{
					bool flag = propagationPhase != PropagationPhase.TrickleDown && propagationPhase != PropagationPhase.AtTarget;
					if (flag)
					{
						return false;
					}
				}
			}
			else
			{
				bool flag2 = propagationPhase != PropagationPhase.AtTarget && propagationPhase != PropagationPhase.BubbleUp;
				if (flag2)
				{
					return false;
				}
			}
			return true;
		}
	}
}
