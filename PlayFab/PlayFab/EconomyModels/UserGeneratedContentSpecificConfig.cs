using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x0200023D RID: 573
	[Serializable]
	public class UserGeneratedContentSpecificConfig : PlayFabBaseModel
	{
		// Token: 0x04000B94 RID: 2964
		public List<string> ContentTypes;

		// Token: 0x04000B95 RID: 2965
		public List<string> Tags;
	}
}
