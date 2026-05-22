using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000032 RID: 50
	[CallbackIdentity(1023)]
	[StructLayout(0, Pack = 8)]
	public struct FileDetailsResult_t
	{
		// Token: 0x04000017 RID: 23
		public const int k_iCallback = 1023;

		// Token: 0x04000018 RID: 24
		public EResult m_eResult;

		// Token: 0x04000019 RID: 25
		public ulong m_ulFileSize;

		// Token: 0x0400001A RID: 26
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
		public byte[] m_FileSHA;

		// Token: 0x0400001B RID: 27
		public uint m_unFlags;
	}
}
