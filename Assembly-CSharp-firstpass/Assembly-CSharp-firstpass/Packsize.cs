using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020001A0 RID: 416
	public static class Packsize
	{
		// Token: 0x0600093D RID: 2365 RVA: 0x0000D7F0 File Offset: 0x0000B9F0
		public static bool Test()
		{
			int num = Marshal.SizeOf(typeof(Packsize.ValvePackingSentinel_t));
			int num2 = Marshal.SizeOf(typeof(RemoteStorageEnumerateUserSubscribedFilesResult_t));
			return num == 32 && num2 == 616;
		}

		// Token: 0x04000AD9 RID: 2777
		public const int value = 8;

		// Token: 0x020001A1 RID: 417
		[StructLayout(0, Pack = 8)]
		private struct ValvePackingSentinel_t
		{
			// Token: 0x04000ADA RID: 2778
			private uint m_u32;

			// Token: 0x04000ADB RID: 2779
			private ulong m_u64;

			// Token: 0x04000ADC RID: 2780
			private ushort m_u16;

			// Token: 0x04000ADD RID: 2781
			private double m_d;
		}
	}
}
