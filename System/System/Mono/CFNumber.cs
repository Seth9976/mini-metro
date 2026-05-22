using System;
using System.Runtime.InteropServices;

namespace Mono
{
	// Token: 0x0200001B RID: 27
	internal class CFNumber : CFObject
	{
		// Token: 0x0600003A RID: 58
		[DllImport("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool CFNumberGetValue(IntPtr handle, IntPtr type, out int value);

		// Token: 0x0600003B RID: 59 RVA: 0x00002408 File Offset: 0x00000608
		public static int AsInt32(IntPtr handle)
		{
			if (handle == IntPtr.Zero)
			{
				return 0;
			}
			int num;
			CFNumber.CFNumberGetValue(handle, (IntPtr)9, out num);
			return num;
		}
	}
}
