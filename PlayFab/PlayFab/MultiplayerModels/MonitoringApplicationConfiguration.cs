using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200010E RID: 270
	[Serializable]
	public class MonitoringApplicationConfiguration : PlayFabBaseModel
	{
		// Token: 0x040006A7 RID: 1703
		public AssetReference AssetReference;

		// Token: 0x040006A8 RID: 1704
		public string ExecutionScriptName;

		// Token: 0x040006A9 RID: 1705
		public string InstallationScriptName;

		// Token: 0x040006AA RID: 1706
		public double? OnStartRuntimeInMinutes;
	}
}
