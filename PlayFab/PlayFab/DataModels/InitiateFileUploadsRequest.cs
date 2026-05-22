using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x0200024B RID: 587
	[Serializable]
	public class InitiateFileUploadsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000BBD RID: 3005
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000BBE RID: 3006
		public EntityKey Entity;

		// Token: 0x04000BBF RID: 3007
		public List<string> FileNames;

		// Token: 0x04000BC0 RID: 3008
		public int? ProfileVersion;
	}
}
