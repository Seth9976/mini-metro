using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003F3 RID: 1011
	[Serializable]
	public class UnlockContainerItemRequest : PlayFabRequestCommon
	{
		// Token: 0x040013EB RID: 5099
		public string CatalogVersion;

		// Token: 0x040013EC RID: 5100
		public string CharacterId;

		// Token: 0x040013ED RID: 5101
		public string ContainerItemId;

		// Token: 0x040013EE RID: 5102
		public Dictionary<string, string> CustomTags;
	}
}
