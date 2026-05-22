using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x02000279 RID: 633
	[Serializable]
	public class ScriptExecutionError : PlayFabBaseModel
	{
		// Token: 0x04000D7C RID: 3452
		public string Error;

		// Token: 0x04000D7D RID: 3453
		public string Message;

		// Token: 0x04000D7E RID: 3454
		public string StackTrace;
	}
}
