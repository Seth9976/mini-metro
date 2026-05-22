using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000182 RID: 386
	[Serializable]
	public class UpdateGroupResponse : PlayFabResultCommon
	{
		// Token: 0x0400082E RID: 2094
		public string OperationReason;

		// Token: 0x0400082F RID: 2095
		public int ProfileVersion;

		// Token: 0x04000830 RID: 2096
		public OperationTypes? SetResult;
	}
}
