using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200009D RID: 157
	[CallbackIdentity(4013)]
	[StructLayout(0, Pack = 8)]
	public struct MusicPlayerSelectsPlaylistEntry_t
	{
		// Token: 0x04000198 RID: 408
		public const int k_iCallback = 4013;

		// Token: 0x04000199 RID: 409
		public int nID;
	}
}
