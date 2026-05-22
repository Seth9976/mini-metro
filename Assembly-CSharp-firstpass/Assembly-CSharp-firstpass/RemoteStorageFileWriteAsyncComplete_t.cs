using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000C4 RID: 196
	[CallbackIdentity(1331)]
	[StructLayout(0, Pack = 8)]
	public struct RemoteStorageFileWriteAsyncComplete_t
	{
		// Token: 0x04000240 RID: 576
		public const int k_iCallback = 1331;

		// Token: 0x04000241 RID: 577
		public EResult m_eResult;
	}
}
