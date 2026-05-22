using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200008C RID: 140
	[Serializable]
	public class CreateBuildWithProcessBasedServerRequest : PlayFabRequestCommon
	{
		// Token: 0x040004D2 RID: 1234
		public bool? AreAssetsReadonly;

		// Token: 0x040004D3 RID: 1235
		public string BuildName;

		// Token: 0x040004D4 RID: 1236
		public Dictionary<string, string> CustomTags;

		// Token: 0x040004D5 RID: 1237
		public List<AssetReferenceParams> GameAssetReferences;

		// Token: 0x040004D6 RID: 1238
		public List<GameCertificateReferenceParams> GameCertificateReferences;

		// Token: 0x040004D7 RID: 1239
		public string GameWorkingDirectory;

		// Token: 0x040004D8 RID: 1240
		public InstrumentationConfiguration InstrumentationConfiguration;

		// Token: 0x040004D9 RID: 1241
		public bool? IsOSPreview;

		// Token: 0x040004DA RID: 1242
		public Dictionary<string, string> Metadata;

		// Token: 0x040004DB RID: 1243
		public MonitoringApplicationConfigurationParams MonitoringApplicationConfiguration;

		// Token: 0x040004DC RID: 1244
		public int MultiplayerServerCountPerVm;

		// Token: 0x040004DD RID: 1245
		public string OsPlatform;

		// Token: 0x040004DE RID: 1246
		public List<Port> Ports;

		// Token: 0x040004DF RID: 1247
		public List<BuildRegionParams> RegionConfigurations;

		// Token: 0x040004E0 RID: 1248
		public string StartMultiplayerServerCommand;

		// Token: 0x040004E1 RID: 1249
		public bool? UseStreamingForAssetDownloads;

		// Token: 0x040004E2 RID: 1250
		public AzureVmSize? VmSize;
	}
}
