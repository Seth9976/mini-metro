using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x02000267 RID: 615
	[Serializable]
	public class ListHttpFunctionsResult : PlayFabResultCommon
	{
		// Token: 0x04000D1C RID: 3356
		public List<HttpFunctionModel> Functions;
	}
}
