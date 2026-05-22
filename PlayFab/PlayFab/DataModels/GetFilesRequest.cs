using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x02000246 RID: 582
	[Serializable]
	public class GetFilesRequest : PlayFabRequestCommon
	{
		// Token: 0x04000BB0 RID: 2992
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000BB1 RID: 2993
		public EntityKey Entity;
	}
}
