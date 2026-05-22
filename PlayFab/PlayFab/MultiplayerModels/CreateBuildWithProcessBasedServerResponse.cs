using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200008D RID: 141
	[Serializable]
	public class CreateBuildWithProcessBasedServerResponse : PlayFabResultCommon
	{
		// Token: 0x040004E3 RID: 1251
		public bool? AreAssetsReadonly;

		// Token: 0x040004E4 RID: 1252
		public string BuildId;

		// Token: 0x040004E5 RID: 1253
		public string BuildName;

		// Token: 0x040004E6 RID: 1254
		public ContainerFlavor? ContainerFlavor;

		// Token: 0x040004E7 RID: 1255
		public DateTime? CreationTime;

		// Token: 0x040004E8 RID: 1256
		public List<AssetReference> GameAssetReferences;

		// Token: 0x040004E9 RID: 1257
		public List<GameCertificateReference> GameCertificateReferences;

		// Token: 0x040004EA RID: 1258
		public string GameWorkingDirectory;

		// Token: 0x040004EB RID: 1259
		public InstrumentationConfiguration InstrumentationConfiguration;

		// Token: 0x040004EC RID: 1260
		public bool? IsOSPreview;

		// Token: 0x040004ED RID: 1261
		public Dictionary<string, string> Metadata;

		// Token: 0x040004EE RID: 1262
		public MonitoringApplicationConfiguration MonitoringApplicationConfiguration;

		// Token: 0x040004EF RID: 1263
		public int MultiplayerServerCountPerVm;

		// Token: 0x040004F0 RID: 1264
		public string OsPlatform;

		// Token: 0x040004F1 RID: 1265
		public List<Port> Ports;

		// Token: 0x040004F2 RID: 1266
		public List<BuildRegion> RegionConfigurations;

		// Token: 0x040004F3 RID: 1267
		public string ServerType;

		// Token: 0x040004F4 RID: 1268
		public string StartMultiplayerServerCommand;

		// Token: 0x040004F5 RID: 1269
		public bool? UseStreamingForAssetDownloads;

		// Token: 0x040004F6 RID: 1270
		public AzureVmSize? VmSize;
	}
}
