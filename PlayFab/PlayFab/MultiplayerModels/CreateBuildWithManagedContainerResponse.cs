using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200008B RID: 139
	[Serializable]
	public class CreateBuildWithManagedContainerResponse : PlayFabResultCommon
	{
		// Token: 0x040004BE RID: 1214
		public bool? AreAssetsReadonly;

		// Token: 0x040004BF RID: 1215
		public string BuildId;

		// Token: 0x040004C0 RID: 1216
		public string BuildName;

		// Token: 0x040004C1 RID: 1217
		public ContainerFlavor? ContainerFlavor;

		// Token: 0x040004C2 RID: 1218
		public DateTime? CreationTime;

		// Token: 0x040004C3 RID: 1219
		public List<AssetReference> GameAssetReferences;

		// Token: 0x040004C4 RID: 1220
		public List<GameCertificateReference> GameCertificateReferences;

		// Token: 0x040004C5 RID: 1221
		public string GameWorkingDirectory;

		// Token: 0x040004C6 RID: 1222
		public InstrumentationConfiguration InstrumentationConfiguration;

		// Token: 0x040004C7 RID: 1223
		public Dictionary<string, string> Metadata;

		// Token: 0x040004C8 RID: 1224
		public MonitoringApplicationConfiguration MonitoringApplicationConfiguration;

		// Token: 0x040004C9 RID: 1225
		public int MultiplayerServerCountPerVm;

		// Token: 0x040004CA RID: 1226
		public string OsPlatform;

		// Token: 0x040004CB RID: 1227
		public List<Port> Ports;

		// Token: 0x040004CC RID: 1228
		public List<BuildRegion> RegionConfigurations;

		// Token: 0x040004CD RID: 1229
		public ServerResourceConstraintParams ServerResourceConstraints;

		// Token: 0x040004CE RID: 1230
		public string ServerType;

		// Token: 0x040004CF RID: 1231
		public string StartMultiplayerServerCommand;

		// Token: 0x040004D0 RID: 1232
		public bool? UseStreamingForAssetDownloads;

		// Token: 0x040004D1 RID: 1233
		public AzureVmSize? VmSize;
	}
}
