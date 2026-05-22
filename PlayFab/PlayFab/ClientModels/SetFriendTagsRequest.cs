using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003B9 RID: 953
	[Serializable]
	public class SetFriendTagsRequest : PlayFabRequestCommon
	{
		// Token: 0x04001355 RID: 4949
		public string FriendPlayFabId;

		// Token: 0x04001356 RID: 4950
		public List<string> Tags;
	}
}
