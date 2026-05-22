using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000035 RID: 53
	[CallbackIdentity(331)]
	[StructLayout(0, Pack = 8)]
	public struct GameOverlayActivated_t
	{
		// Token: 0x04000024 RID: 36
		public const int k_iCallback = 331;

		// Token: 0x04000025 RID: 37
		public byte m_bActive;
	}
}
