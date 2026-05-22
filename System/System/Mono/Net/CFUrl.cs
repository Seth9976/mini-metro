using System;
using System.Runtime.InteropServices;

namespace Mono.Net
{
	// Token: 0x02000061 RID: 97
	internal class CFUrl : CFObject
	{
		// Token: 0x060000F2 RID: 242 RVA: 0x00002380 File Offset: 0x00000580
		public CFUrl(IntPtr handle, bool own)
			: base(handle, own)
		{
		}

		// Token: 0x060000F3 RID: 243
		[DllImport("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation")]
		private static extern IntPtr CFURLCreateWithString(IntPtr allocator, IntPtr str, IntPtr baseURL);

		// Token: 0x060000F4 RID: 244 RVA: 0x00004294 File Offset: 0x00002494
		public static CFUrl Create(string absolute)
		{
			if (string.IsNullOrEmpty(absolute))
			{
				return null;
			}
			CFString cfstring = CFString.Create(absolute);
			IntPtr intPtr = CFUrl.CFURLCreateWithString(IntPtr.Zero, cfstring.Handle, IntPtr.Zero);
			cfstring.Dispose();
			if (intPtr == IntPtr.Zero)
			{
				return null;
			}
			return new CFUrl(intPtr, true);
		}
	}
}
