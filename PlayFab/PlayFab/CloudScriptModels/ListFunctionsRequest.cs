using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x02000265 RID: 613
	[Serializable]
	public class ListFunctionsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D1A RID: 3354
		public Dictionary<string, string> CustomTags;
	}
}
