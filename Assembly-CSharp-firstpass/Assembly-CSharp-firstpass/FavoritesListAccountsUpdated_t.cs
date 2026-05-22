using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000081 RID: 129
	[CallbackIdentity(516)]
	[StructLayout(0, Pack = 8)]
	public struct FavoritesListAccountsUpdated_t
	{
		// Token: 0x0400014D RID: 333
		public const int k_iCallback = 516;

		// Token: 0x0400014E RID: 334
		public EResult m_eResult;
	}
}
