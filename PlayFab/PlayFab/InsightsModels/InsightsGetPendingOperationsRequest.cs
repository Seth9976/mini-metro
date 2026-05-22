using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.InsightsModels
{
	// Token: 0x0200014E RID: 334
	[Serializable]
	public class InsightsGetPendingOperationsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000792 RID: 1938
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000793 RID: 1939
		public string OperationType;
	}
}
