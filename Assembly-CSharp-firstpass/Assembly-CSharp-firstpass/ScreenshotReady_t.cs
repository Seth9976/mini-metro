using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000C6 RID: 198
	[CallbackIdentity(2301)]
	[StructLayout(0, Pack = 8)]
	public struct ScreenshotReady_t
	{
		// Token: 0x04000247 RID: 583
		public const int k_iCallback = 2301;

		// Token: 0x04000248 RID: 584
		public ScreenshotHandle m_hLocal;

		// Token: 0x04000249 RID: 585
		public EResult m_eResult;
	}
}
