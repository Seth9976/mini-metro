using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000395 RID: 917
	[Serializable]
	public class PlayerStatisticVersion : PlayFabBaseModel
	{
		// Token: 0x040012F2 RID: 4850
		public DateTime ActivationTime;

		// Token: 0x040012F3 RID: 4851
		public DateTime? DeactivationTime;

		// Token: 0x040012F4 RID: 4852
		public DateTime? ScheduledActivationTime;

		// Token: 0x040012F5 RID: 4853
		public DateTime? ScheduledDeactivationTime;

		// Token: 0x040012F6 RID: 4854
		public string StatisticName;

		// Token: 0x040012F7 RID: 4855
		public uint Version;
	}
}
