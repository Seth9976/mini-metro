using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000422 RID: 1058
	[Serializable]
	public class ValueToDateModel : PlayFabBaseModel
	{
		// Token: 0x04001489 RID: 5257
		public string Currency;

		// Token: 0x0400148A RID: 5258
		public uint TotalValue;

		// Token: 0x0400148B RID: 5259
		public string TotalValueAsDecimal;
	}
}
