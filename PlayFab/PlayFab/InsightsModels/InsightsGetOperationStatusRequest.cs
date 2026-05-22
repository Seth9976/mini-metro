using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.InsightsModels
{
	// Token: 0x0200014C RID: 332
	[Serializable]
	public class InsightsGetOperationStatusRequest : PlayFabRequestCommon
	{
		// Token: 0x04000788 RID: 1928
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000789 RID: 1929
		public string OperationId;
	}
}
