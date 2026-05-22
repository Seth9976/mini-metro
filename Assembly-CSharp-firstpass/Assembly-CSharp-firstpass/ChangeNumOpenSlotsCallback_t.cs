using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200008C RID: 140
	[CallbackIdentity(5304)]
	[StructLayout(0, Pack = 8)]
	public struct ChangeNumOpenSlotsCallback_t
	{
		// Token: 0x04000181 RID: 385
		public const int k_iCallback = 5304;

		// Token: 0x04000182 RID: 386
		public EResult m_eResult;
	}
}
