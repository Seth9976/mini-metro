using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x02000277 RID: 631
	[Serializable]
	public class RegisterHttpFunctionRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D75 RID: 3445
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000D76 RID: 3446
		public string FunctionName;

		// Token: 0x04000D77 RID: 3447
		public string FunctionUrl;
	}
}
