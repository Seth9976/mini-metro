using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200009A RID: 154
	[CallbackIdentity(4110)]
	[StructLayout(0, Pack = 8)]
	public struct MusicPlayerWantsLooped_t
	{
		// Token: 0x04000192 RID: 402
		public const int k_iCallback = 4110;

		// Token: 0x04000193 RID: 403
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bLooped;
	}
}
