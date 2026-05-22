using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000034 RID: 52
	[CallbackIdentity(304)]
	[StructLayout(0, Pack = 8)]
	public struct PersonaStateChange_t
	{
		// Token: 0x04000021 RID: 33
		public const int k_iCallback = 304;

		// Token: 0x04000022 RID: 34
		public ulong m_ulSteamID;

		// Token: 0x04000023 RID: 35
		public EPersonaChange m_nChangeFlags;
	}
}
