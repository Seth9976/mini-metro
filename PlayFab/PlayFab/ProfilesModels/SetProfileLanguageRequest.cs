using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x02000065 RID: 101
	[Serializable]
	public class SetProfileLanguageRequest : PlayFabRequestCommon
	{
		// Token: 0x040003BE RID: 958
		public Dictionary<string, string> CustomTags;

		// Token: 0x040003BF RID: 959
		public EntityKey Entity;

		// Token: 0x040003C0 RID: 960
		public int? ExpectedVersion;

		// Token: 0x040003C1 RID: 961
		public string Language;
	}
}
