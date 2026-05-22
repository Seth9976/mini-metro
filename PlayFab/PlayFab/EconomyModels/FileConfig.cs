using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001D8 RID: 472
	[Serializable]
	public class FileConfig : PlayFabBaseModel
	{
		// Token: 0x04000A54 RID: 2644
		public List<string> ContentTypes;

		// Token: 0x04000A55 RID: 2645
		public List<string> Tags;
	}
}
