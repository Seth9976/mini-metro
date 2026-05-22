using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000125 RID: 293
	[Serializable]
	public class ScheduledStandbySettings : PlayFabBaseModel
	{
		// Token: 0x040006FE RID: 1790
		public bool IsEnabled;

		// Token: 0x040006FF RID: 1791
		public List<Schedule> ScheduleList;
	}
}
