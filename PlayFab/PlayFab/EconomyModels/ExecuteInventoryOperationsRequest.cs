using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001D6 RID: 470
	[Serializable]
	public class ExecuteInventoryOperationsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A4D RID: 2637
		public string CollectionId;

		// Token: 0x04000A4E RID: 2638
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000A4F RID: 2639
		public EntityKey Entity;

		// Token: 0x04000A50 RID: 2640
		public string IdempotencyId;

		// Token: 0x04000A51 RID: 2641
		public List<InventoryOperation> Operations;
	}
}
