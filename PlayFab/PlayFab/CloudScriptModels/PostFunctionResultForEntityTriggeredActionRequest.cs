using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x02000270 RID: 624
	[Serializable]
	public class PostFunctionResultForEntityTriggeredActionRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D5E RID: 3422
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000D5F RID: 3423
		public EntityKey Entity;

		// Token: 0x04000D60 RID: 3424
		public ExecuteFunctionResult FunctionResult;
	}
}
