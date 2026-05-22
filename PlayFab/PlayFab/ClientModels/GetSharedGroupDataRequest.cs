using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000332 RID: 818
	[Serializable]
	public class GetSharedGroupDataRequest : PlayFabRequestCommon
	{
		// Token: 0x0400114D RID: 4429
		public bool? GetMembers;

		// Token: 0x0400114E RID: 4430
		public List<string> Keys;

		// Token: 0x0400114F RID: 4431
		public string SharedGroupId;
	}
}
