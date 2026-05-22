using System;
using System.Runtime.InteropServices;

namespace Mono
{
	// Token: 0x0200001A RID: 26
	internal class CFArray : CFObject
	{
		// Token: 0x06000034 RID: 52 RVA: 0x00002380 File Offset: 0x00000580
		public CFArray(IntPtr handle, bool own)
			: base(handle, own)
		{
		}

		// Token: 0x06000035 RID: 53 RVA: 0x0000238C File Offset: 0x0000058C
		static CFArray()
		{
			IntPtr intPtr = CFObject.dlopen("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation", 0);
			if (intPtr == IntPtr.Zero)
			{
				return;
			}
			try
			{
				CFArray.kCFTypeArrayCallbacks = CFObject.GetIndirect(intPtr, "kCFTypeArrayCallBacks");
			}
			finally
			{
				CFObject.dlclose(intPtr);
			}
		}

		// Token: 0x06000036 RID: 54
		[DllImport("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation")]
		private static extern IntPtr CFArrayGetCount(IntPtr handle);

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000037 RID: 55 RVA: 0x000023E0 File Offset: 0x000005E0
		public int Count
		{
			get
			{
				return (int)CFArray.CFArrayGetCount(base.Handle);
			}
		}

		// Token: 0x06000038 RID: 56
		[DllImport("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation")]
		private static extern IntPtr CFArrayGetValueAtIndex(IntPtr handle, IntPtr index);

		// Token: 0x17000006 RID: 6
		public IntPtr this[int index]
		{
			get
			{
				return CFArray.CFArrayGetValueAtIndex(base.Handle, (IntPtr)index);
			}
		}

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr kCFTypeArrayCallbacks;
	}
}
