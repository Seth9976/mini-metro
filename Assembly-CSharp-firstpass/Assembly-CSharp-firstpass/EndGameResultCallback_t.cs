using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000088 RID: 136
	[CallbackIdentity(5215)]
	[StructLayout(0, Pack = 8)]
	public struct EndGameResultCallback_t
	{
		// Token: 0x04000173 RID: 371
		public const int k_iCallback = 5215;

		// Token: 0x04000174 RID: 372
		public EResult m_eResult;

		// Token: 0x04000175 RID: 373
		public ulong ullUniqueGameID;
	}
}
