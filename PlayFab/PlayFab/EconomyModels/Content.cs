using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels
{
	// Token: 0x020001C1 RID: 449
	[Serializable]
	public class Content : PlayFabBaseModel
	{
		// Token: 0x04000927 RID: 2343
		public string Id;

		// Token: 0x04000928 RID: 2344
		public string MaxClientVersion;

		// Token: 0x04000929 RID: 2345
		public string MinClientVersion;

		// Token: 0x0400092A RID: 2346
		public List<string> Tags;

		// Token: 0x0400092B RID: 2347
		public string Type;

		// Token: 0x0400092C RID: 2348
		public string Url;
	}
}
