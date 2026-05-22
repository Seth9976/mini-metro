using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000D1 RID: 209
	[CallbackIdentity(3410)]
	[StructLayout(0, Pack = 8)]
	public struct StartPlaytimeTrackingResult_t
	{
		// Token: 0x04000272 RID: 626
		public const int k_iCallback = 3410;

		// Token: 0x04000273 RID: 627
		public EResult m_eResult;
	}
}
