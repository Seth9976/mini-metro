using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000172 RID: 370
	[Serializable]
	public class ListGroupBlocksRequest : PlayFabRequestCommon
	{
		// Token: 0x04000806 RID: 2054
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000807 RID: 2055
		public EntityKey Group;
	}
}
