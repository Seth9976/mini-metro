using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000181 RID: 385
	[Serializable]
	public class UpdateGroupRequest : PlayFabRequestCommon
	{
		// Token: 0x04000828 RID: 2088
		public string AdminRoleId;

		// Token: 0x04000829 RID: 2089
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400082A RID: 2090
		public int? ExpectedProfileVersion;

		// Token: 0x0400082B RID: 2091
		public EntityKey Group;

		// Token: 0x0400082C RID: 2092
		public string GroupName;

		// Token: 0x0400082D RID: 2093
		public string MemberRoleId;
	}
}
