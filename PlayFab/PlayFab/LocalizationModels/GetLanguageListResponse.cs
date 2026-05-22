using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.LocalizationModels
{
	// Token: 0x02000148 RID: 328
	[Serializable]
	public class GetLanguageListResponse : PlayFabResultCommon
	{
		// Token: 0x0400077B RID: 1915
		public List<string> LanguageList;
	}
}
