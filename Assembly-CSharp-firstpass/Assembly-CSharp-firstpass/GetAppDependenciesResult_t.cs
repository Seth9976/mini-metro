using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000D7 RID: 215
	[CallbackIdentity(3416)]
	[StructLayout(0, Pack = 8)]
	public struct GetAppDependenciesResult_t
	{
		// Token: 0x04000286 RID: 646
		public const int k_iCallback = 3416;

		// Token: 0x04000287 RID: 647
		public EResult m_eResult;

		// Token: 0x04000288 RID: 648
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x04000289 RID: 649
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		public AppId_t[] m_rgAppIDs;

		// Token: 0x0400028A RID: 650
		public uint m_nNumAppDependencies;

		// Token: 0x0400028B RID: 651
		public uint m_nTotalNumAppDependencies;
	}
}
