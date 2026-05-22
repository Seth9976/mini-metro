using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x02000247 RID: 583
	[Serializable]
	public class GetFilesResponse : PlayFabResultCommon
	{
		// Token: 0x04000BB2 RID: 2994
		public EntityKey Entity;

		// Token: 0x04000BB3 RID: 2995
		public Dictionary<string, GetFileMetadata> Metadata;

		// Token: 0x04000BB4 RID: 2996
		public int ProfileVersion;
	}
}
