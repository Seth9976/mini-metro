using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200002E RID: 46
	[CallbackIdentity(1005)]
	[StructLayout(0, Pack = 8)]
	public struct DlcInstalled_t
	{
		// Token: 0x0400000C RID: 12
		public const int k_iCallback = 1005;

		// Token: 0x0400000D RID: 13
		public AppId_t m_nAppID;
	}
}
