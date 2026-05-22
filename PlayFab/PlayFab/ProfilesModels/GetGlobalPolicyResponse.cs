using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x0200005D RID: 93
	[Serializable]
	public class GetGlobalPolicyResponse : PlayFabResultCommon
	{
		// Token: 0x040003AD RID: 941
		public List<EntityPermissionStatement> Permissions;
	}
}
