using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002B4 RID: 692
	[Serializable]
	public class CatalogItemContainerInfo : PlayFabBaseModel
	{
		// Token: 0x04000E58 RID: 3672
		public List<string> ItemContents;

		// Token: 0x04000E59 RID: 3673
		public string KeyItemId;

		// Token: 0x04000E5A RID: 3674
		public List<string> ResultTableContents;

		// Token: 0x04000E5B RID: 3675
		public Dictionary<string, uint> VirtualCurrencyContents;
	}
}
