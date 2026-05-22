using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x02000240 RID: 576
	[Serializable]
	public class DeleteFilesRequest : PlayFabRequestCommon
	{
		// Token: 0x04000B9C RID: 2972
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000B9D RID: 2973
		public EntityKey Entity;

		// Token: 0x04000B9E RID: 2974
		public List<string> FileNames;

		// Token: 0x04000B9F RID: 2975
		public int? ProfileVersion;
	}
}
