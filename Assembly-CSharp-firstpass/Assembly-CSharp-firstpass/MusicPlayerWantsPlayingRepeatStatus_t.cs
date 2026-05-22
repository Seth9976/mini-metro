using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200009E RID: 158
	[CallbackIdentity(4114)]
	[StructLayout(0, Pack = 8)]
	public struct MusicPlayerWantsPlayingRepeatStatus_t
	{
		// Token: 0x0400019A RID: 410
		public const int k_iCallback = 4114;

		// Token: 0x0400019B RID: 411
		public int m_nPlayingRepeatStatus;
	}
}
