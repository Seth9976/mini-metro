using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x0200025C RID: 604
	[Serializable]
	public class ExecuteEntityCloudScriptRequest : PlayFabRequestCommon
	{
		// Token: 0x04000CF7 RID: 3319
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000CF8 RID: 3320
		public EntityKey Entity;

		// Token: 0x04000CF9 RID: 3321
		public string FunctionName;

		// Token: 0x04000CFA RID: 3322
		public object FunctionParameter;

		// Token: 0x04000CFB RID: 3323
		public bool? GeneratePlayStreamEvent;

		// Token: 0x04000CFC RID: 3324
		public CloudScriptRevisionOption? RevisionSelection;

		// Token: 0x04000CFD RID: 3325
		public int? SpecificRevision;
	}
}
