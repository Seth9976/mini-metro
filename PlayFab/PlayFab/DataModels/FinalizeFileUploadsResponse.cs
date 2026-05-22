using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x02000244 RID: 580
	[Serializable]
	public class FinalizeFileUploadsResponse : PlayFabResultCommon
	{
		// Token: 0x04000BA8 RID: 2984
		public EntityKey Entity;

		// Token: 0x04000BA9 RID: 2985
		public Dictionary<string, GetFileMetadata> Metadata;

		// Token: 0x04000BAA RID: 2986
		public int ProfileVersion;
	}
}
