using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x02000173 RID: 371
	[Serializable]
	public class ListGroupBlocksResponse : PlayFabResultCommon
	{
		// Token: 0x04000808 RID: 2056
		public List<GroupBlock> BlockedEntities;
	}
}
