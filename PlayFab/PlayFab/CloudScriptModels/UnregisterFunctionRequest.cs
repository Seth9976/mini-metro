using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x0200027F RID: 639
	[Serializable]
	public class UnregisterFunctionRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D96 RID: 3478
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000D97 RID: 3479
		public string FunctionName;
	}
}
