using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001D7 RID: 471
	[Serializable]
	public class ExecuteInventoryOperationsResponse : PlayFabResultCommon
	{
		// Token: 0x04000A52 RID: 2642
		public string IdempotencyId;

		// Token: 0x04000A53 RID: 2643
		public List<string> TransactionIds;
	}
}
