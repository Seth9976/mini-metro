using System;
using System.Runtime.InteropServices;

namespace Mono
{
	// Token: 0x0200001E RID: 30
	internal class CFDictionary : CFObject
	{
		// Token: 0x06000047 RID: 71 RVA: 0x00002558 File Offset: 0x00000758
		static CFDictionary()
		{
			IntPtr intPtr = CFObject.dlopen("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation", 0);
			if (intPtr == IntPtr.Zero)
			{
				return;
			}
			try
			{
				CFDictionary.KeyCallbacks = CFObject.GetIndirect(intPtr, "kCFTypeDictionaryKeyCallBacks");
				CFDictionary.ValueCallbacks = CFObject.GetIndirect(intPtr, "kCFTypeDictionaryValueCallBacks");
			}
			finally
			{
				CFObject.dlclose(intPtr);
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002380 File Offset: 0x00000580
		public CFDictionary(IntPtr handle, bool own)
			: base(handle, own)
		{
		}

		// Token: 0x06000049 RID: 73
		[DllImport("/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation")]
		private static extern IntPtr CFDictionaryGetValue(IntPtr handle, IntPtr key);

		// Token: 0x0600004A RID: 74 RVA: 0x000025BC File Offset: 0x000007BC
		public IntPtr GetValue(IntPtr key)
		{
			return CFDictionary.CFDictionaryGetValue(base.Handle, key);
		}

		// Token: 0x17000007 RID: 7
		public IntPtr this[IntPtr key]
		{
			get
			{
				return this.GetValue(key);
			}
		}

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr KeyCallbacks;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr ValueCallbacks;
	}
}
