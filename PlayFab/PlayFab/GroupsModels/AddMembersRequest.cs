using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000156 RID: 342
	[Serializable]
	public class AddMembersRequest : PlayFabRequestCommon
	{
		// Token: 0x040007AA RID: 1962
		public Dictionary<string, string> CustomTags;

		// Token: 0x040007AB RID: 1963
		public EntityKey Group;

		// Token: 0x040007AC RID: 1964
		public List<EntityKey> Members;

		// Token: 0x040007AD RID: 1965
		public string RoleId;
	}
}
