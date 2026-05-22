using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x02000062 RID: 98
	[Serializable]
	public class SetEntityProfilePolicyResponse : PlayFabResultCommon
	{
		// Token: 0x040003BB RID: 955
		public List<EntityPermissionStatement> Permissions;
	}
}
