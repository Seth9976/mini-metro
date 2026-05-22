using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.GroupsModels
{
	// Token: 0x0200015B RID: 347
	[Serializable]
	public class CreateGroupRequest : PlayFabRequestCommon
	{
		// Token: 0x040007BD RID: 1981
		public Dictionary<string, string> CustomTags;

		// Token: 0x040007BE RID: 1982
		public EntityKey Entity;

		// Token: 0x040007BF RID: 1983
		public string GroupName;
	}
}
