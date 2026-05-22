using System;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x0200011B RID: 283
	internal static class Platform
	{
		// Token: 0x06000576 RID: 1398
		[DllImport("libc")]
		private static extern int uname(IntPtr buf);

		// Token: 0x06000577 RID: 1399 RVA: 0x0001C710 File Offset: 0x0001A910
		private static void CheckOS()
		{
			if (Environment.OSVersion.Platform != PlatformID.Unix)
			{
				Platform.checkedOS = true;
				return;
			}
			IntPtr intPtr = Marshal.AllocHGlobal(8192);
			if (Platform.uname(intPtr) == 0)
			{
				string text = Marshal.PtrToStringAnsi(intPtr);
				if (!(text == "Darwin"))
				{
					if (!(text == "FreeBSD"))
					{
						if (!(text == "AIX"))
						{
							if (!(text == "OS400"))
							{
								if (text == "OpenBSD")
								{
									Platform.isOpenBSD = true;
								}
							}
							else
							{
								Platform.isIBMi = true;
							}
						}
						else
						{
							Platform.isAix = true;
						}
					}
					else
					{
						Platform.isFreeBSD = true;
					}
				}
				else
				{
					Platform.isMacOS = true;
				}
			}
			Marshal.FreeHGlobal(intPtr);
			Platform.checkedOS = true;
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000578 RID: 1400 RVA: 0x0001C7C0 File Offset: 0x0001A9C0
		public static bool IsMacOS
		{
			get
			{
				if (!Platform.checkedOS)
				{
					try
					{
						Platform.CheckOS();
					}
					catch (DllNotFoundException)
					{
						Platform.isMacOS = false;
					}
				}
				return Platform.isMacOS;
			}
		}

		// Token: 0x04000512 RID: 1298
		private static bool checkedOS;

		// Token: 0x04000513 RID: 1299
		private static bool isMacOS;

		// Token: 0x04000514 RID: 1300
		private static bool isAix;

		// Token: 0x04000515 RID: 1301
		private static bool isIBMi;

		// Token: 0x04000516 RID: 1302
		private static bool isFreeBSD;

		// Token: 0x04000517 RID: 1303
		private static bool isOpenBSD;
	}
}
