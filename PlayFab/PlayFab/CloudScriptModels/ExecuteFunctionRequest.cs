using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x0200025D RID: 605
	[Serializable]
	public class ExecuteFunctionRequest : PlayFabRequestCommon
	{
		// Token: 0x04000CFE RID: 3326
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000CFF RID: 3327
		public EntityKey Entity;

		// Token: 0x04000D00 RID: 3328
		public string FunctionName;

		// Token: 0x04000D01 RID: 3329
		public object FunctionParameter;

		// Token: 0x04000D02 RID: 3330
		public bool? GeneratePlayStreamEvent;
	}
}
