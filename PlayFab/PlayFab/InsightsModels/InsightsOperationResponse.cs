using System;
using PlayFab.SharedModels;

namespace PlayFab.InsightsModels
{
	// Token: 0x02000150 RID: 336
	[Serializable]
	public class InsightsOperationResponse : PlayFabResultCommon
	{
		// Token: 0x04000795 RID: 1941
		public string Message;

		// Token: 0x04000796 RID: 1942
		public string OperationId;

		// Token: 0x04000797 RID: 1943
		public string OperationType;
	}
}
