using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200016E RID: 366
	[Serializable]
	public class IsMemberRequest : PlayFabRequestCommon
	{
		// Token: 0x040007FE RID: 2046
		public Dictionary<string, string> CustomTags;

		// Token: 0x040007FF RID: 2047
		public EntityKey Entity;

		// Token: 0x04000800 RID: 2048
		public EntityKey Group;

		// Token: 0x04000801 RID: 2049
		public string RoleId;
	}
}
