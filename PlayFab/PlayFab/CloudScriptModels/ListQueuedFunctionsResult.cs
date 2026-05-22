using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x02000268 RID: 616
	[Serializable]
	public class ListQueuedFunctionsResult : PlayFabResultCommon
	{
		// Token: 0x04000D1D RID: 3357
		public List<QueuedFunctionModel> Functions;
	}
}
