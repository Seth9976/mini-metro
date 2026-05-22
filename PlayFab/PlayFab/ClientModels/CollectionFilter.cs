using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002B9 RID: 697
	[Serializable]
	public class CollectionFilter : PlayFabBaseModel
	{
		// Token: 0x04000E6C RID: 3692
		public List<Container_Dictionary_String_String> Excludes;

		// Token: 0x04000E6D RID: 3693
		public List<Container_Dictionary_String_String> Includes;
	}
}
