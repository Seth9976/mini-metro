using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000070 RID: 112
	[CallbackIdentity(2103)]
	[StructLayout(0, Pack = 8)]
	public struct HTTPRequestDataReceived_t
	{
		// Token: 0x04000109 RID: 265
		public const int k_iCallback = 2103;

		// Token: 0x0400010A RID: 266
		public HTTPRequestHandle m_hRequest;

		// Token: 0x0400010B RID: 267
		public ulong m_ulContextValue;

		// Token: 0x0400010C RID: 268
		public uint m_cOffset;

		// Token: 0x0400010D RID: 269
		public uint m_cBytesReceived;
	}
}
