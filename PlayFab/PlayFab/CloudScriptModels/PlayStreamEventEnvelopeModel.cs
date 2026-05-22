using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x0200026F RID: 623
	[Serializable]
	public class PlayStreamEventEnvelopeModel : PlayFabBaseModel
	{
		// Token: 0x04000D58 RID: 3416
		public string EntityId;

		// Token: 0x04000D59 RID: 3417
		public string EntityType;

		// Token: 0x04000D5A RID: 3418
		public string EventData;

		// Token: 0x04000D5B RID: 3419
		public string EventName;

		// Token: 0x04000D5C RID: 3420
		public string EventNamespace;

		// Token: 0x04000D5D RID: 3421
		public string EventSettings;
	}
}
