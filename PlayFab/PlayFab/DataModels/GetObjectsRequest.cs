using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x02000248 RID: 584
	[Serializable]
	public class GetObjectsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000BB5 RID: 2997
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000BB6 RID: 2998
		public EntityKey Entity;

		// Token: 0x04000BB7 RID: 2999
		public bool? EscapeObject;
	}
}
