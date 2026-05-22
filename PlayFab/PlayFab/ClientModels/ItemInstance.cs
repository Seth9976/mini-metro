using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000348 RID: 840
	[Serializable]
	public class ItemInstance : PlayFabBaseModel
	{
		// Token: 0x04001179 RID: 4473
		public string Annotation;

		// Token: 0x0400117A RID: 4474
		public List<string> BundleContents;

		// Token: 0x0400117B RID: 4475
		public string BundleParent;

		// Token: 0x0400117C RID: 4476
		public string CatalogVersion;

		// Token: 0x0400117D RID: 4477
		public Dictionary<string, string> CustomData;

		// Token: 0x0400117E RID: 4478
		public string DisplayName;

		// Token: 0x0400117F RID: 4479
		public DateTime? Expiration;

		// Token: 0x04001180 RID: 4480
		public string ItemClass;

		// Token: 0x04001181 RID: 4481
		public string ItemId;

		// Token: 0x04001182 RID: 4482
		public string ItemInstanceId;

		// Token: 0x04001183 RID: 4483
		public DateTime? PurchaseDate;

		// Token: 0x04001184 RID: 4484
		public int? RemainingUses;

		// Token: 0x04001185 RID: 4485
		public string UnitCurrency;

		// Token: 0x04001186 RID: 4486
		public uint UnitPrice;

		// Token: 0x04001187 RID: 4487
		public int? UsesIncrementedBy;
	}
}
