using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003F2 RID: 1010
	[Serializable]
	public class UnlockContainerInstanceRequest : PlayFabRequestCommon
	{
		// Token: 0x040013E6 RID: 5094
		public string CatalogVersion;

		// Token: 0x040013E7 RID: 5095
		public string CharacterId;

		// Token: 0x040013E8 RID: 5096
		public string ContainerItemInstanceId;

		// Token: 0x040013E9 RID: 5097
		public Dictionary<string, string> CustomTags;

		// Token: 0x040013EA RID: 5098
		public string KeyItemInstanceId;
	}
}
