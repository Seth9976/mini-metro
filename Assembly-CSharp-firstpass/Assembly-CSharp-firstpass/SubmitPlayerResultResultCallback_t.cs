using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000087 RID: 135
	[CallbackIdentity(5214)]
	[StructLayout(0, Pack = 8)]
	public struct SubmitPlayerResultResultCallback_t
	{
		// Token: 0x0400016F RID: 367
		public const int k_iCallback = 5214;

		// Token: 0x04000170 RID: 368
		public EResult m_eResult;

		// Token: 0x04000171 RID: 369
		public ulong ullUniqueGameID;

		// Token: 0x04000172 RID: 370
		public CSteamID steamIDPlayer;
	}
}
