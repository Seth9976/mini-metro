using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000383 RID: 899
	[Serializable]
	public class LogStatement : PlayFabBaseModel
	{
		// Token: 0x04001284 RID: 4740
		public object Data;

		// Token: 0x04001285 RID: 4741
		public string Level;

		// Token: 0x04001286 RID: 4742
		public string Message;
	}
}
