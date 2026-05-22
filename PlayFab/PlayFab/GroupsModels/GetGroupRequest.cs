using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000165 RID: 357
	[Serializable]
	public class GetGroupRequest : PlayFabRequestCommon
	{
		// Token: 0x040007DA RID: 2010
		public Dictionary<string, string> CustomTags;

		// Token: 0x040007DB RID: 2011
		public EntityKey Group;

		// Token: 0x040007DC RID: 2012
		public string GroupName;
	}
}
