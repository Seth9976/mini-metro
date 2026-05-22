using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001CC RID: 460
	[Serializable]
	public class DeleteInventoryCollectionRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A34 RID: 2612
		public string CollectionId;

		// Token: 0x04000A35 RID: 2613
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000A36 RID: 2614
		public EntityKey Entity;
	}
}
