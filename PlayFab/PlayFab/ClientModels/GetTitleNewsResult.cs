using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200033B RID: 827
	[Serializable]
	public class GetTitleNewsResult : PlayFabResultCommon
	{
		// Token: 0x0400115E RID: 4446
		public List<TitleNewsItem> News;
	}
}
