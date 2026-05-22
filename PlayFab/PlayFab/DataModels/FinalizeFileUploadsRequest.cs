using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x02000243 RID: 579
	[Serializable]
	public class FinalizeFileUploadsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000BA4 RID: 2980
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000BA5 RID: 2981
		public EntityKey Entity;

		// Token: 0x04000BA6 RID: 2982
		public List<string> FileNames;

		// Token: 0x04000BA7 RID: 2983
		public int ProfileVersion;
	}
}
