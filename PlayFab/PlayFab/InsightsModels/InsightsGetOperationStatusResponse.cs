using System;
using PlayFab.SharedModels;

namespace PlayFab.InsightsModels
{
	// Token: 0x0200014D RID: 333
	[Serializable]
	public class InsightsGetOperationStatusResponse : PlayFabResultCommon
	{
		// Token: 0x0400078A RID: 1930
		public string Message;

		// Token: 0x0400078B RID: 1931
		public DateTime OperationCompletedTime;

		// Token: 0x0400078C RID: 1932
		public string OperationId;

		// Token: 0x0400078D RID: 1933
		public DateTime OperationLastUpdated;

		// Token: 0x0400078E RID: 1934
		public DateTime OperationStartedTime;

		// Token: 0x0400078F RID: 1935
		public string OperationType;

		// Token: 0x04000790 RID: 1936
		public int OperationValue;

		// Token: 0x04000791 RID: 1937
		public string Status;
	}
}
