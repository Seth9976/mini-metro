using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200010F RID: 271
	[Serializable]
	public class MonitoringApplicationConfigurationParams : PlayFabBaseModel
	{
		// Token: 0x040006AB RID: 1707
		public AssetReferenceParams AssetReference;

		// Token: 0x040006AC RID: 1708
		public string ExecutionScriptName;

		// Token: 0x040006AD RID: 1709
		public string InstallationScriptName;

		// Token: 0x040006AE RID: 1710
		public double? OnStartRuntimeInMinutes;
	}
}
