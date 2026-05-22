using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200002C RID: 44
	[CallbackIdentity(3901)]
	[StructLayout(0, Pack = 8)]
	public struct SteamAppInstalled_t
	{
		// Token: 0x04000008 RID: 8
		public const int k_iCallback = 3901;

		// Token: 0x04000009 RID: 9
		public AppId_t m_nAppID;
	}
}
