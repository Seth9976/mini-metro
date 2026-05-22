using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003AC RID: 940
	[Serializable]
	public class RemoveSharedGroupMembersRequest : PlayFabRequestCommon
	{
		// Token: 0x04001336 RID: 4918
		public List<string> PlayFabIds;

		// Token: 0x04001337 RID: 4919
		public string SharedGroupId;
	}
}
