using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000073 RID: 115
	[Serializable]
	public class BuildRegion : PlayFabBaseModel
	{
		// Token: 0x04000449 RID: 1097
		public CurrentServerStats CurrentServerStats;

		// Token: 0x0400044A RID: 1098
		public DynamicStandbySettings DynamicStandbySettings;

		// Token: 0x0400044B RID: 1099
		public bool IsAssetReplicationComplete;

		// Token: 0x0400044C RID: 1100
		public int MaxServers;

		// Token: 0x0400044D RID: 1101
		public int? MultiplayerServerCountPerVm;

		// Token: 0x0400044E RID: 1102
		public string Region;

		// Token: 0x0400044F RID: 1103
		public ScheduledStandbySettings ScheduledStandbySettings;

		// Token: 0x04000450 RID: 1104
		public int StandbyServers;

		// Token: 0x04000451 RID: 1105
		public string Status;

		// Token: 0x04000452 RID: 1106
		public AzureVmSize? VmSize;
	}
}
