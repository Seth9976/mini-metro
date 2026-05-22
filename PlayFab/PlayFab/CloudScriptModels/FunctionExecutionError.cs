using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x0200025F RID: 607
	[Serializable]
	public class FunctionExecutionError : PlayFabBaseModel
	{
		// Token: 0x04000D08 RID: 3336
		public string Error;

		// Token: 0x04000D09 RID: 3337
		public string Message;

		// Token: 0x04000D0A RID: 3338
		public string StackTrace;
	}
}
