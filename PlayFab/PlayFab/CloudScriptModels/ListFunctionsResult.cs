using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x02000266 RID: 614
	[Serializable]
	public class ListFunctionsResult : PlayFabResultCommon
	{
		// Token: 0x04000D1B RID: 3355
		public List<FunctionModel> Functions;
	}
}
