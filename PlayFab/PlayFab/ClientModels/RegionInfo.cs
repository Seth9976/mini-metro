using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020003A1 RID: 929
	[Serializable]
	public class RegionInfo : PlayFabBaseModel
	{
		// Token: 0x0400131D RID: 4893
		public bool Available;

		// Token: 0x0400131E RID: 4894
		public string Name;

		// Token: 0x0400131F RID: 4895
		public string PingUrl;

		// Token: 0x04001320 RID: 4896
		public Region? Region;
	}
}
