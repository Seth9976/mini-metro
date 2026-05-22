using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x02000271 RID: 625
	[Serializable]
	public class PostFunctionResultForFunctionExecutionRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D61 RID: 3425
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000D62 RID: 3426
		public EntityKey Entity;

		// Token: 0x04000D63 RID: 3427
		public ExecuteFunctionResult FunctionResult;
	}
}
