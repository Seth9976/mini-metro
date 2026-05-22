using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001BF RID: 447
	[Serializable]
	public class CatalogSpecificConfig : PlayFabBaseModel
	{
		// Token: 0x0400091A RID: 2330
		public List<string> ContentTypes;

		// Token: 0x0400091B RID: 2331
		public List<string> Tags;
	}
}
