using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x02000225 RID: 549
	[Serializable]
	public class SetItemModerationStateRequest : PlayFabRequestCommon
	{
		// Token: 0x04000B53 RID: 2899
		public CatalogAlternateId AlternateId;

		// Token: 0x04000B54 RID: 2900
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000B55 RID: 2901
		public string Id;

		// Token: 0x04000B56 RID: 2902
		public string Reason;

		// Token: 0x04000B57 RID: 2903
		public ModerationStatus? Status;
	}
}
