using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200006F RID: 111
	[CallbackIdentity(2102)]
	[StructLayout(0, Pack = 8)]
	public struct HTTPRequestHeadersReceived_t
	{
		// Token: 0x04000106 RID: 262
		public const int k_iCallback = 2102;

		// Token: 0x04000107 RID: 263
		public HTTPRequestHandle m_hRequest;

		// Token: 0x04000108 RID: 264
		public ulong m_ulContextValue;
	}
}
