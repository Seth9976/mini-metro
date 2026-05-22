using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000099 RID: 153
	[CallbackIdentity(4109)]
	[StructLayout(0, Pack = 8)]
	public struct MusicPlayerWantsShuffled_t
	{
		// Token: 0x04000190 RID: 400
		public const int k_iCallback = 4109;

		// Token: 0x04000191 RID: 401
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bShuffled;
	}
}
