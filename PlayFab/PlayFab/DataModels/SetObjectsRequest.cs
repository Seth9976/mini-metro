using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x02000251 RID: 593
	[Serializable]
	public class SetObjectsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000BD3 RID: 3027
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000BD4 RID: 3028
		public EntityKey Entity;

		// Token: 0x04000BD5 RID: 3029
		public int? ExpectedProfileVersion;

		// Token: 0x04000BD6 RID: 3030
		public List<SetObject> Objects;
	}
}
