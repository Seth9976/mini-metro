using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x02000273 RID: 627
	[Serializable]
	public class PostFunctionResultForScheduledTaskRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D69 RID: 3433
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000D6A RID: 3434
		public EntityKey Entity;

		// Token: 0x04000D6B RID: 3435
		public ExecuteFunctionResult FunctionResult;

		// Token: 0x04000D6C RID: 3436
		public NameIdentifier ScheduledTaskId;
	}
}
