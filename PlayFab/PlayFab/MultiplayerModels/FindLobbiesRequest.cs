using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000B1 RID: 177
	[Serializable]
	public class FindLobbiesRequest : PlayFabRequestCommon
	{
		// Token: 0x04000574 RID: 1396
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000575 RID: 1397
		public string Filter;

		// Token: 0x04000576 RID: 1398
		public string OrderBy;

		// Token: 0x04000577 RID: 1399
		public PaginationRequest Pagination;
	}
}
