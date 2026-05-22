using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200004E RID: 78
	[CallbackIdentity(115)]
	[StructLayout(0, Pack = 8)]
	public struct GSPolicyResponse_t
	{
		// Token: 0x04000074 RID: 116
		public const int k_iCallback = 115;

		// Token: 0x04000075 RID: 117
		public byte m_bSecure;
	}
}
