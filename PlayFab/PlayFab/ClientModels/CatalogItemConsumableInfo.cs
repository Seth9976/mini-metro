using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002B3 RID: 691
	[Serializable]
	public class CatalogItemConsumableInfo : PlayFabBaseModel
	{
		// Token: 0x04000E55 RID: 3669
		public uint? UsageCount;

		// Token: 0x04000E56 RID: 3670
		public uint? UsagePeriod;

		// Token: 0x04000E57 RID: 3671
		public string UsagePeriodGroup;
	}
}
