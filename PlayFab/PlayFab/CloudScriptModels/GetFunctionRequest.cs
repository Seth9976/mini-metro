using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x02000261 RID: 609
	[Serializable]
	public class GetFunctionRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D0E RID: 3342
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000D0F RID: 3343
		public string FunctionName;
	}
}
