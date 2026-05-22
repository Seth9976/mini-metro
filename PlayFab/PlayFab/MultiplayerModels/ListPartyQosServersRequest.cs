using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000F8 RID: 248
	[Serializable]
	public class ListPartyQosServersRequest : PlayFabRequestCommon
	{
		// Token: 0x04000651 RID: 1617
		public Dictionary<string, string> CustomTags;
	}
}
