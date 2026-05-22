using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003A6 RID: 934
	[Serializable]
	public class RemoveContactEmailRequest : PlayFabRequestCommon
	{
		// Token: 0x04001333 RID: 4915
		public Dictionary<string, string> CustomTags;
	}
}
