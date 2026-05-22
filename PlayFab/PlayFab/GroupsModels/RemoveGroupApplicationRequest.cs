using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200017D RID: 381
	[Serializable]
	public class RemoveGroupApplicationRequest : PlayFabRequestCommon
	{
		// Token: 0x0400081B RID: 2075
		public Dictionary<string, string> CustomTags;

		// Token: 0x0400081C RID: 2076
		public EntityKey Entity;

		// Token: 0x0400081D RID: 2077
		public EntityKey Group;
	}
}
