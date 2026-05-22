using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200006A RID: 106
	[Serializable]
	public class AssetSummary : PlayFabBaseModel
	{
		// Token: 0x040003CC RID: 972
		public string FileName;

		// Token: 0x040003CD RID: 973
		public Dictionary<string, string> Metadata;
	}
}
