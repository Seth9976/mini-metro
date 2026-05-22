using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001E9 RID: 489
	[Serializable]
	public class GetItemContainersResponse : PlayFabResultCommon
	{
		// Token: 0x04000A85 RID: 2693
		public List<CatalogItem> Containers;

		// Token: 0x04000A86 RID: 2694
		public string ContinuationToken;
	}
}
