using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000126 RID: 294
	[Serializable]
	public class ServerDetails : PlayFabBaseModel
	{
		// Token: 0x04000700 RID: 1792
		public string Fqdn;

		// Token: 0x04000701 RID: 1793
		public string IPV4Address;

		// Token: 0x04000702 RID: 1794
		public List<Port> Ports;

		// Token: 0x04000703 RID: 1795
		public string Region;
	}
}
