using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000045 RID: 69
	[CallbackIdentity(347)]
	[StructLayout(0, Pack = 8)]
	public struct SetPersonaNameResponse_t
	{
		// Token: 0x0400005C RID: 92
		public const int k_iCallback = 347;

		// Token: 0x0400005D RID: 93
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bSuccess;

		// Token: 0x0400005E RID: 94
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bLocalSuccess;

		// Token: 0x0400005F RID: 95
		public EResult m_result;
	}
}
