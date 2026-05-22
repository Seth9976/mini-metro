using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200008A RID: 138
	[Serializable]
	public class CreateBuildWithManagedContainerRequest : PlayFabRequestCommon
	{
		// Token: 0x040004AC RID: 1196
		public bool? AreAssetsReadonly;

		// Token: 0x040004AD RID: 1197
		public string BuildName;

		// Token: 0x040004AE RID: 1198
		public ContainerFlavor? ContainerFlavor;

		// Token: 0x040004AF RID: 1199
		public Dictionary<string, string> CustomTags;

		// Token: 0x040004B0 RID: 1200
		public List<AssetReferenceParams> GameAssetReferences;

		// Token: 0x040004B1 RID: 1201
		public List<GameCertificateReferenceParams> GameCertificateReferences;

		// Token: 0x040004B2 RID: 1202
		public string GameWorkingDirectory;

		// Token: 0x040004B3 RID: 1203
		public InstrumentationConfiguration InstrumentationConfiguration;

		// Token: 0x040004B4 RID: 1204
		public Dictionary<string, string> Metadata;

		// Token: 0x040004B5 RID: 1205
		public MonitoringApplicationConfigurationParams MonitoringApplicationConfiguration;

		// Token: 0x040004B6 RID: 1206
		public int MultiplayerServerCountPerVm;

		// Token: 0x040004B7 RID: 1207
		public List<Port> Ports;

		// Token: 0x040004B8 RID: 1208
		public List<BuildRegionParams> RegionConfigurations;

		// Token: 0x040004B9 RID: 1209
		public ServerResourceConstraintParams ServerResourceConstraints;

		// Token: 0x040004BA RID: 1210
		public string StartMultiplayerServerCommand;

		// Token: 0x040004BB RID: 1211
		public bool? UseStreamingForAssetDownloads;

		// Token: 0x040004BC RID: 1212
		public AzureVmSize? VmSize;

		// Token: 0x040004BD RID: 1213
		public WindowsCrashDumpConfiguration WindowsCrashDumpConfiguration;
	}
}
