using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002EA RID: 746
	[Serializable]
	public class GetCharacterInventoryRequest : PlayFabRequestCommon
	{
		// Token: 0x040010A5 RID: 4261
		public string CatalogVersion;

		// Token: 0x040010A6 RID: 4262
		public string CharacterId;

		// Token: 0x040010A7 RID: 4263
		public Dictionary<string, string> CustomTags;
	}
}
