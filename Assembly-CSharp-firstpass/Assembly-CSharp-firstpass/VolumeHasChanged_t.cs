using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000090 RID: 144
	[CallbackIdentity(4002)]
	[StructLayout(0, Pack = 8)]
	public struct VolumeHasChanged_t
	{
		// Token: 0x04000186 RID: 390
		public const int k_iCallback = 4002;

		// Token: 0x04000187 RID: 391
		public float m_flNewVolume;
	}
}
