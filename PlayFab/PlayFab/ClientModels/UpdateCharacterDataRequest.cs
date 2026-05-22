using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003F6 RID: 1014
	[Serializable]
	public class UpdateCharacterDataRequest : PlayFabRequestCommon
	{
		// Token: 0x040013F4 RID: 5108
		public string CharacterId;

		// Token: 0x040013F5 RID: 5109
		public Dictionary<string, string> CustomTags;

		// Token: 0x040013F6 RID: 5110
		public Dictionary<string, string> Data;

		// Token: 0x040013F7 RID: 5111
		public List<string> KeysToRemove;

		// Token: 0x040013F8 RID: 5112
		public UserDataPermission? Permission;
	}
}
