using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002B0 RID: 688
	[Serializable]
	public class CartItem : PlayFabBaseModel
	{
		// Token: 0x04000E38 RID: 3640
		public string Description;

		// Token: 0x04000E39 RID: 3641
		public string DisplayName;

		// Token: 0x04000E3A RID: 3642
		public string ItemClass;

		// Token: 0x04000E3B RID: 3643
		public string ItemId;

		// Token: 0x04000E3C RID: 3644
		public string ItemInstanceId;

		// Token: 0x04000E3D RID: 3645
		public Dictionary<string, uint> RealCurrencyPrices;

		// Token: 0x04000E3E RID: 3646
		public Dictionary<string, uint> VCAmount;

		// Token: 0x04000E3F RID: 3647
		public Dictionary<string, uint> VirtualCurrencyPrices;
	}
}
