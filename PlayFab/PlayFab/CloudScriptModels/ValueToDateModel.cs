using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x02000280 RID: 640
	[Serializable]
	public class ValueToDateModel : PlayFabBaseModel
	{
		// Token: 0x04000D98 RID: 3480
		public string Currency;

		// Token: 0x04000D99 RID: 3481
		public uint TotalValue;

		// Token: 0x04000D9A RID: 3482
		public string TotalValueAsDecimal;
	}
}
