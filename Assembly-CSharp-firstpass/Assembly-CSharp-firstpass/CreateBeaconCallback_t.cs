using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200008A RID: 138
	[CallbackIdentity(5302)]
	[StructLayout(0, Pack = 8)]
	public struct CreateBeaconCallback_t
	{
		// Token: 0x0400017B RID: 379
		public const int k_iCallback = 5302;

		// Token: 0x0400017C RID: 380
		public EResult m_eResult;

		// Token: 0x0400017D RID: 381
		public PartyBeaconID_t m_ulBeaconID;
	}
}
