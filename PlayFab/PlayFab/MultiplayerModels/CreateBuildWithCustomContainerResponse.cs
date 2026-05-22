using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000089 RID: 137
	[Serializable]
	public class CreateBuildWithCustomContainerResponse : PlayFabResultCommon
	{
		// Token: 0x04000498 RID: 1176
		public bool? AreAssetsReadonly;

		// Token: 0x04000499 RID: 1177
		public string BuildId;

		// Token: 0x0400049A RID: 1178
		public string BuildName;

		// Token: 0x0400049B RID: 1179
		public ContainerFlavor? ContainerFlavor;

		// Token: 0x0400049C RID: 1180
		public string ContainerRunCommand;

		// Token: 0x0400049D RID: 1181
		public DateTime? CreationTime;

		// Token: 0x0400049E RID: 1182
		public ContainerImageReference CustomGameContainerImage;

		// Token: 0x0400049F RID: 1183
		public List<AssetReference> GameAssetReferences;

		// Token: 0x040004A0 RID: 1184
		public List<GameCertificateReference> GameCertificateReferences;

		// Token: 0x040004A1 RID: 1185
		public LinuxInstrumentationConfiguration LinuxInstrumentationConfiguration;

		// Token: 0x040004A2 RID: 1186
		public Dictionary<string, string> Metadata;

		// Token: 0x040004A3 RID: 1187
		public MonitoringApplicationConfiguration MonitoringApplicationConfiguration;

		// Token: 0x040004A4 RID: 1188
		public int MultiplayerServerCountPerVm;

		// Token: 0x040004A5 RID: 1189
		public string OsPlatform;

		// Token: 0x040004A6 RID: 1190
		public List<Port> Ports;

		// Token: 0x040004A7 RID: 1191
		public List<BuildRegion> RegionConfigurations;

		// Token: 0x040004A8 RID: 1192
		public ServerResourceConstraintParams ServerResourceConstraints;

		// Token: 0x040004A9 RID: 1193
		public string ServerType;

		// Token: 0x040004AA RID: 1194
		public bool? UseStreamingForAssetDownloads;

		// Token: 0x040004AB RID: 1195
		public AzureVmSize? VmSize;
	}
}
