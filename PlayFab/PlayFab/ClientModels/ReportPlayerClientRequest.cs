using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003B0 RID: 944
	[Serializable]
	public class ReportPlayerClientRequest : PlayFabRequestCommon
	{
		// Token: 0x0400133C RID: 4924
		public string Comment;

		// Token: 0x0400133D RID: 4925
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400133E RID: 4926
		public string ReporteeId;
	}
}
