using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200026F RID: 623
	internal interface IScheduler
	{
		// Token: 0x06000FBE RID: 4030
		void Unschedule(ScheduledItem item);

		// Token: 0x06000FBF RID: 4031
		void Schedule(ScheduledItem item);

		// Token: 0x06000FC0 RID: 4032
		void UpdateScheduledEvents();
	}
}
