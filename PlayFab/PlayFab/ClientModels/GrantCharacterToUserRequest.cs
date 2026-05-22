using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000346 RID: 838
	[Serializable]
	public class GrantCharacterToUserRequest : PlayFabRequestCommon
	{
		// Token: 0x04001172 RID: 4466
		public string CatalogVersion;

		// Token: 0x04001173 RID: 4467
		public string CharacterName;

		// Token: 0x04001174 RID: 4468
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001175 RID: 4469
		public string ItemId;
	}
}
