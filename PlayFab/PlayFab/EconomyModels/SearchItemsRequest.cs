using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000223 RID: 547
	[Serializable]
	public class SearchItemsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000B48 RID: 2888
		public string ContinuationToken;

		// Token: 0x04000B49 RID: 2889
		public int Count;

		// Token: 0x04000B4A RID: 2890
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000B4B RID: 2891
		public EntityKey Entity;

		// Token: 0x04000B4C RID: 2892
		public string Filter;

		// Token: 0x04000B4D RID: 2893
		public string OrderBy;

		// Token: 0x04000B4E RID: 2894
		public string Search;

		// Token: 0x04000B4F RID: 2895
		public string Select;

		// Token: 0x04000B50 RID: 2896
		public StoreReference Store;
	}
}
