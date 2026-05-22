using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002D5 RID: 725
	[Serializable]
	public class ExecuteCloudScriptRequest : PlayFabRequestCommon
	{
		// Token: 0x04001046 RID: 4166
		public Dictionary<string, string> CustomTags;

		// Token: 0x04001047 RID: 4167
		public string FunctionName;

		// Token: 0x04001048 RID: 4168
		public object FunctionParameter;

		// Token: 0x04001049 RID: 4169
		public bool? GeneratePlayStreamEvent;

		// Token: 0x0400104A RID: 4170
		public CloudScriptRevisionOption? RevisionSelection;

		// Token: 0x0400104B RID: 4171
		public int? SpecificRevision;
	}
}
