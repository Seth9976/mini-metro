using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000077 RID: 119
	[CallbackIdentity(502)]
	[StructLayout(0, Pack = 8)]
	public struct FavoritesListChanged_t
	{
		// Token: 0x04000120 RID: 288
		public const int k_iCallback = 502;

		// Token: 0x04000121 RID: 289
		public uint m_nIP;

		// Token: 0x04000122 RID: 290
		public uint m_nQueryPort;

		// Token: 0x04000123 RID: 291
		public uint m_nConnPort;

		// Token: 0x04000124 RID: 292
		public uint m_nAppID;

		// Token: 0x04000125 RID: 293
		public uint m_nFlags;

		// Token: 0x04000126 RID: 294
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bAdd;

		// Token: 0x04000127 RID: 295
		public AccountID_t m_unAccountId;
	}
}
