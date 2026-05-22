using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000233 RID: 563
	[Serializable]
	public class TransferInventoryItemsResponse : PlayFabResultCommon
	{
		// Token: 0x04000B7F RID: 2943
		public List<string> GivingTransactionIds;

		// Token: 0x04000B80 RID: 2944
		public string IdempotencyId;

		// Token: 0x04000B81 RID: 2945
		public List<string> ReceivingTransactionIds;
	}
}
