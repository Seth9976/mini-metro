using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000389 RID: 905
	public interface IVisualElementScheduler
	{
		// Token: 0x06001856 RID: 6230
		IVisualElementScheduledItem Execute(Action<TimerState> timerUpdateEvent);

		// Token: 0x06001857 RID: 6231
		IVisualElementScheduledItem Execute(Action updateEvent);
	}
}
