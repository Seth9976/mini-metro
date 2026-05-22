using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000124 RID: 292
	[Serializable]
	public class Schedule : PlayFabBaseModel
	{
		// Token: 0x040006F8 RID: 1784
		public string Description;

		// Token: 0x040006F9 RID: 1785
		public DateTime EndTime;

		// Token: 0x040006FA RID: 1786
		public bool IsDisabled;

		// Token: 0x040006FB RID: 1787
		public bool IsRecurringWeekly;

		// Token: 0x040006FC RID: 1788
		public DateTime StartTime;

		// Token: 0x040006FD RID: 1789
		public int TargetStandby;
	}
}
