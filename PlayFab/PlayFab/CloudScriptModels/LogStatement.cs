using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x0200026B RID: 619
	[Serializable]
	public class LogStatement : PlayFabBaseModel
	{
		// Token: 0x04000D3A RID: 3386
		public object Data;

		// Token: 0x04000D3B RID: 3387
		public string Level;

		// Token: 0x04000D3C RID: 3388
		public string Message;
	}
}
