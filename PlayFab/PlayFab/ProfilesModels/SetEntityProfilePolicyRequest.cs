using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x02000061 RID: 97
	[Serializable]
	public class SetEntityProfilePolicyRequest : PlayFabRequestCommon
	{
		// Token: 0x040003B8 RID: 952
		public Dictionary<string, string> CustomTags;

		// Token: 0x040003B9 RID: 953
		public EntityKey Entity;

		// Token: 0x040003BA RID: 954
		public List<EntityPermissionStatement> Statements;
	}
}
