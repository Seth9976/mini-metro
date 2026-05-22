using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000074 RID: 116
	[Serializable]
	public class BuildRegionParams : PlayFabBaseModel
	{
		// Token: 0x04000453 RID: 1107
		public DynamicStandbySettings DynamicStandbySettings;

		// Token: 0x04000454 RID: 1108
		public int MaxServers;

		// Token: 0x04000455 RID: 1109
		public int? MultiplayerServerCountPerVm;

		// Token: 0x04000456 RID: 1110
		public string Region;

		// Token: 0x04000457 RID: 1111
		public ScheduledStandbySettings ScheduledStandbySettings;

		// Token: 0x04000458 RID: 1112
		public int StandbyServers;

		// Token: 0x04000459 RID: 1113
		public AzureVmSize? VmSize;
	}
}
