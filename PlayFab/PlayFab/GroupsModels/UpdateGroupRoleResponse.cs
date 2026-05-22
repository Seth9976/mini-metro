using System;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000184 RID: 388
	[Serializable]
	public class UpdateGroupRoleResponse : PlayFabResultCommon
	{
		// Token: 0x04000836 RID: 2102
		public string OperationReason;

		// Token: 0x04000837 RID: 2103
		public int ProfileVersion;

		// Token: 0x04000838 RID: 2104
		public OperationTypes? SetResult;
	}
}
