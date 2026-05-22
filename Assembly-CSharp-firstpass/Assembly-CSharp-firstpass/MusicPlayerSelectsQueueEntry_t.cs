using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200009C RID: 156
	[CallbackIdentity(4012)]
	[StructLayout(0, Pack = 8)]
	public struct MusicPlayerSelectsQueueEntry_t
	{
		// Token: 0x04000196 RID: 406
		public const int k_iCallback = 4012;

		// Token: 0x04000197 RID: 407
		public int nID;
	}
}
