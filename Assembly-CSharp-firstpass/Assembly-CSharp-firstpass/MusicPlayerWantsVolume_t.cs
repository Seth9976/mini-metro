using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200009B RID: 155
	[CallbackIdentity(4011)]
	[StructLayout(0, Pack = 8)]
	public struct MusicPlayerWantsVolume_t
	{
		// Token: 0x04000194 RID: 404
		public const int k_iCallback = 4011;

		// Token: 0x04000195 RID: 405
		public float m_flNewVolume;
	}
}
