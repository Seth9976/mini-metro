using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002AC RID: 684
	[Serializable]
	public class AttributeInstallRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E34 RID: 3636
		public string Adid;

		// Token: 0x04000E35 RID: 3637
		public string Idfa;
	}
}
