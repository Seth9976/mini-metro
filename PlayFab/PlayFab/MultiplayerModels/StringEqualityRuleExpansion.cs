using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000130 RID: 304
	[Serializable]
	public class StringEqualityRuleExpansion : PlayFabBaseModel
	{
		// Token: 0x04000723 RID: 1827
		public List<bool> EnabledOverrides;

		// Token: 0x04000724 RID: 1828
		public uint SecondsBetweenExpansions;
	}
}
