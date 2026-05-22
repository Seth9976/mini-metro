using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003FC RID: 1020
	[Serializable]
	public class UpdateSharedGroupDataRequest : PlayFabRequestCommon
	{
		// Token: 0x040013FF RID: 5119
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001400 RID: 5120
		public Dictionary<string, string> Data;

		// Token: 0x04001401 RID: 5121
		public List<string> KeysToRemove;

		// Token: 0x04001402 RID: 5122
		public UserDataPermission? Permission;

		// Token: 0x04001403 RID: 5123
		public string SharedGroupId;
	}
}
