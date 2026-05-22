using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x0200023E RID: 574
	[Serializable]
	public class AbortFileUploadsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000B96 RID: 2966
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000B97 RID: 2967
		public EntityKey Entity;

		// Token: 0x04000B98 RID: 2968
		public List<string> FileNames;

		// Token: 0x04000B99 RID: 2969
		public int? ProfileVersion;
	}
}
