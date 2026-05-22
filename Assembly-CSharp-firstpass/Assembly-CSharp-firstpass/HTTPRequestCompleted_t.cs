using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200006E RID: 110
	[CallbackIdentity(2101)]
	[StructLayout(0, Pack = 8)]
	public struct HTTPRequestCompleted_t
	{
		// Token: 0x04000100 RID: 256
		public const int k_iCallback = 2101;

		// Token: 0x04000101 RID: 257
		public HTTPRequestHandle m_hRequest;

		// Token: 0x04000102 RID: 258
		public ulong m_ulContextValue;

		// Token: 0x04000103 RID: 259
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bRequestSuccessful;

		// Token: 0x04000104 RID: 260
		public EHTTPStatusCode m_eStatusCode;

		// Token: 0x04000105 RID: 261
		public uint m_unBodySize;
	}
}
