using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200015F RID: 351
	[Serializable]
	public class DeleteGroupRequest : PlayFabRequestCommon
	{
		// Token: 0x040007CE RID: 1998
		public Dictionary<string, string> CustomTags;

		// Token: 0x040007CF RID: 1999
		public EntityKey Group;
	}
}
