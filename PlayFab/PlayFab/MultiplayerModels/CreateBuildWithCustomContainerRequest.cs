using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000088 RID: 136
	[Serializable]
	public class CreateBuildWithCustomContainerRequest : PlayFabRequestCommon
	{
		// Token: 0x04000487 RID: 1159
		public bool? AreAssetsReadonly;

		// Token: 0x04000488 RID: 1160
		public string BuildName;

		// Token: 0x04000489 RID: 1161
		public ContainerFlavor? ContainerFlavor;

		// Token: 0x0400048A RID: 1162
		public ContainerImageReference ContainerImageReference;

		// Token: 0x0400048B RID: 1163
		public string ContainerRunCommand;

		// Token: 0x0400048C RID: 1164
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400048D RID: 1165
		public List<AssetReferenceParams> GameAssetReferences;

		// Token: 0x0400048E RID: 1166
		public List<GameCertificateReferenceParams> GameCertificateReferences;

		// Token: 0x0400048F RID: 1167
		public LinuxInstrumentationConfiguration LinuxInstrumentationConfiguration;

		// Token: 0x04000490 RID: 1168
		public Dictionary<string, string> Metadata;

		// Token: 0x04000491 RID: 1169
		public MonitoringApplicationConfigurationParams MonitoringApplicationConfiguration;

		// Token: 0x04000492 RID: 1170
		public int MultiplayerServerCountPerVm;

		// Token: 0x04000493 RID: 1171
		public List<Port> Ports;

		// Token: 0x04000494 RID: 1172
		public List<BuildRegionParams> RegionConfigurations;

		// Token: 0x04000495 RID: 1173
		public ServerResourceConstraintParams ServerResourceConstraints;

		// Token: 0x04000496 RID: 1174
		public bool? UseStreamingForAssetDownloads;

		// Token: 0x04000497 RID: 1175
		public AzureVmSize? VmSize;
	}
}
