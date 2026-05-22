using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003C6 RID: 966
	[Serializable]
	public class StoreItem : PlayFabBaseModel
	{
		// Token: 0x0400137A RID: 4986
		public object CustomData;

		// Token: 0x0400137B RID: 4987
		public uint? DisplayPosition;

		// Token: 0x0400137C RID: 4988
		public string ItemId;

		// Token: 0x0400137D RID: 4989
		public Dictionary<string, uint> RealCurrencyPrices;

		// Token: 0x0400137E RID: 4990
		public Dictionary<string, uint> VirtualCurrencyPrices;
	}
}
