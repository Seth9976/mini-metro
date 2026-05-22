using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002C2 RID: 706
	[Serializable]
	public class ConsumePSNEntitlementsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E81 RID: 3713
		public string CatalogVersion;

		// Token: 0x04000E82 RID: 3714
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000E83 RID: 3715
		public int ServiceLabel;
	}
}
