using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x02000063 RID: 99
	[Serializable]
	public class SetGlobalPolicyRequest : PlayFabRequestCommon
	{
		// Token: 0x040003BC RID: 956
		public Dictionary<string, string> CustomTags;

		// Token: 0x040003BD RID: 957
		public List<EntityPermissionStatement> Permissions;
	}
}
