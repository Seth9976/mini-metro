using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000FA RID: 250
	[CallbackIdentity(4624)]
	[StructLayout(0, Pack = 8)]
	public struct GetOPFSettingsResult_t
	{
		// Token: 0x040002FD RID: 765
		public const int k_iCallback = 4624;

		// Token: 0x040002FE RID: 766
		public EResult m_eResult;

		// Token: 0x040002FF RID: 767
		public AppId_t m_unVideoAppID;
	}
}
