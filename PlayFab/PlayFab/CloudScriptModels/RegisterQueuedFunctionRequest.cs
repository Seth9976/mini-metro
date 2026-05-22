using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x02000278 RID: 632
	[Serializable]
	public class RegisterQueuedFunctionRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D78 RID: 3448
		public string ConnectionString;

		// Token: 0x04000D79 RID: 3449
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000D7A RID: 3450
		public string FunctionName;

		// Token: 0x04000D7B RID: 3451
		public string QueueName;
	}
}
