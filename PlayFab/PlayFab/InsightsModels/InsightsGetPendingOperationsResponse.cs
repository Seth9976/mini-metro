using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.InsightsModels
{
	// Token: 0x0200014F RID: 335
	[Serializable]
	public class InsightsGetPendingOperationsResponse : PlayFabResultCommon
	{
		// Token: 0x04000794 RID: 1940
		public List<InsightsGetOperationStatusResponse> PendingOperations;
	}
}
