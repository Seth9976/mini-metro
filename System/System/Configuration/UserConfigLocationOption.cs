using System;

namespace System.Configuration
{
	// Token: 0x0200013B RID: 315
	internal enum UserConfigLocationOption : uint
	{
		// Token: 0x04000566 RID: 1382
		Product = 32U,
		// Token: 0x04000567 RID: 1383
		Product_VersionMajor,
		// Token: 0x04000568 RID: 1384
		Product_VersionMinor,
		// Token: 0x04000569 RID: 1385
		Product_VersionBuild = 36U,
		// Token: 0x0400056A RID: 1386
		Product_VersionRevision = 40U,
		// Token: 0x0400056B RID: 1387
		Company_Product = 48U,
		// Token: 0x0400056C RID: 1388
		Company_Product_VersionMajor,
		// Token: 0x0400056D RID: 1389
		Company_Product_VersionMinor,
		// Token: 0x0400056E RID: 1390
		Company_Product_VersionBuild = 52U,
		// Token: 0x0400056F RID: 1391
		Company_Product_VersionRevision = 56U,
		// Token: 0x04000570 RID: 1392
		Evidence = 64U,
		// Token: 0x04000571 RID: 1393
		Other = 32768U
	}
}
