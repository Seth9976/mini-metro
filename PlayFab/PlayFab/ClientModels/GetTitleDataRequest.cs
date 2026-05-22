using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000338 RID: 824
	[Serializable]
	public class GetTitleDataRequest : PlayFabRequestCommon
	{
		// Token: 0x0400115A RID: 4442
		public List<string> Keys;

		// Token: 0x0400115B RID: 4443
		public string OverrideLabel;
	}
}
