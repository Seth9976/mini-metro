using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000DD RID: 221
	[CallbackIdentity(117)]
	[StructLayout(0, Pack = 8)]
	public struct IPCFailure_t
	{
		// Token: 0x0400029B RID: 667
		public const int k_iCallback = 117;

		// Token: 0x0400029C RID: 668
		public byte m_eFailureType;
	}
}
