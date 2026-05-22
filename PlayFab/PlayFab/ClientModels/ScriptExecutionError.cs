using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003B6 RID: 950
	[Serializable]
	public class ScriptExecutionError : PlayFabBaseModel
	{
		// Token: 0x0400134E RID: 4942
		public string Error;

		// Token: 0x0400134F RID: 4943
		public string Message;

		// Token: 0x04001350 RID: 4944
		public string StackTrace;
	}
}
