using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003FE RID: 1022
	[Serializable]
	public class UpdateUserDataRequest : PlayFabRequestCommon
	{
		// Token: 0x04001404 RID: 5124
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001405 RID: 5125
		public Dictionary<string, string> Data;

		// Token: 0x04001406 RID: 5126
		public List<string> KeysToRemove;

		// Token: 0x04001407 RID: 5127
		public UserDataPermission? Permission;
	}
}
