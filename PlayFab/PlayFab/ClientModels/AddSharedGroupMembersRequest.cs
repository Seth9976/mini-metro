using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002A2 RID: 674
	[Serializable]
	public class AddSharedGroupMembersRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E18 RID: 3608
		public List<string> PlayFabIds;

		// Token: 0x04000E19 RID: 3609
		public string SharedGroupId;
	}
}
