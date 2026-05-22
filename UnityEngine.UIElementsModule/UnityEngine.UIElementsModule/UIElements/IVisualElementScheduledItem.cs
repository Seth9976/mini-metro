using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000388 RID: 904
	public interface IVisualElementScheduledItem
	{
		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06001850 RID: 6224
		bool isActive { get; }

		// Token: 0x06001851 RID: 6225
		void Resume();

		// Token: 0x06001852 RID: 6226
		void Pause();

		// Token: 0x06001853 RID: 6227
		void ExecuteLater(long delayMs);

		// Token: 0x06001854 RID: 6228
		IVisualElementScheduledItem StartingIn(long delayMs);

		// Token: 0x06001855 RID: 6229
		IVisualElementScheduledItem Every(long intervalMs);
	}
}
