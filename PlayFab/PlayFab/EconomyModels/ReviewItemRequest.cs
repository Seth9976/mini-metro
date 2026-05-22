using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x0200021F RID: 543
	[Serializable]
	public class ReviewItemRequest : PlayFabRequestCommon
	{
		// Token: 0x04000B3F RID: 2879
		public CatalogAlternateId AlternateId;

		// Token: 0x04000B40 RID: 2880
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000B41 RID: 2881
		public EntityKey Entity;

		// Token: 0x04000B42 RID: 2882
		public string Id;

		// Token: 0x04000B43 RID: 2883
		public Review Review;
	}
}
