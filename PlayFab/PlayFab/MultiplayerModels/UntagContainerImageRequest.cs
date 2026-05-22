using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200013E RID: 318
	[Serializable]
	public class UntagContainerImageRequest : PlayFabRequestCommon
	{
		// Token: 0x04000755 RID: 1877
		public Dictionary<string, string> CustomTags;

		// Token: 0x04000756 RID: 1878
		public string ImageName;

		// Token: 0x04000757 RID: 1879
		public string Tag;
	}
}
