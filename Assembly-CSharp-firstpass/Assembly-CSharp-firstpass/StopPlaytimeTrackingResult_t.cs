using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000D2 RID: 210
	[CallbackIdentity(3411)]
	[StructLayout(0, Pack = 8)]
	public struct StopPlaytimeTrackingResult_t
	{
		// Token: 0x04000274 RID: 628
		public const int k_iCallback = 3411;

		// Token: 0x04000275 RID: 629
		public EResult m_eResult;
	}
}
