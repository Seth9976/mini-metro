using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000BC RID: 188
	[Serializable]
	public class GetBuildResponse : PlayFabResultCommon
	{
		// Token: 0x04000592 RID: 1426
		public bool? AreAssetsReadonly;

		// Token: 0x04000593 RID: 1427
		public string BuildId;

		// Token: 0x04000594 RID: 1428
		public string BuildName;

		// Token: 0x04000595 RID: 1429
		public string BuildStatus;

		// Token: 0x04000596 RID: 1430
		public ContainerFlavor? ContainerFlavor;

		// Token: 0x04000597 RID: 1431
		public string ContainerRunCommand;

		// Token: 0x04000598 RID: 1432
		public DateTime? CreationTime;

		// Token: 0x04000599 RID: 1433
		public ContainerImageReference CustomGameContainerImage;

		// Token: 0x0400059A RID: 1434
		public List<AssetReference> GameAssetReferences;

		// Token: 0x0400059B RID: 1435
		public List<GameCertificateReference> GameCertificateReferences;

		// Token: 0x0400059C RID: 1436
		public InstrumentationConfiguration InstrumentationConfiguration;

		// Token: 0x0400059D RID: 1437
		public Dictionary<string, string> Metadata;

		// Token: 0x0400059E RID: 1438
		public int MultiplayerServerCountPerVm;

		// Token: 0x0400059F RID: 1439
		public string OsPlatform;

		// Token: 0x040005A0 RID: 1440
		public List<Port> Ports;

		// Token: 0x040005A1 RID: 1441
		public List<BuildRegion> RegionConfigurations;

		// Token: 0x040005A2 RID: 1442
		public ServerResourceConstraintParams ServerResourceConstraints;

		// Token: 0x040005A3 RID: 1443
		public string ServerType;

		// Token: 0x040005A4 RID: 1444
		public string StartMultiplayerServerCommand;

		// Token: 0x040005A5 RID: 1445
		public AzureVmSize? VmSize;
	}
}
